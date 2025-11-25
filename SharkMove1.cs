using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharkMove1 : MonoBehaviour
{
    public bool DEBUG_POS;

    public Transform player;
    public Transform boat;

    PlayerStats playerStats;

    public Vector3 nextPos;
    public Vector3 dirVector;

    public float radiusMin = 10.0f;
    public float radiusMax = 20.0f;
    public float distanceMin = 1f;

    //상어 체력
    public int hp = 100;

    //상어 속도
    float speed;

    // 애니메이터
    Animator anim;

    //상어가 죽었는가 나타내는 플레그
    bool isDead = false;

    public float attackDamage;
    public float attackDelay;
    public float attackDelayTimer;

    // Start is called before the first frame update
    void Start()
    {
        nextPos = GenNextMove();

        anim = GetComponent<Animator>();

        playerStats = player.gameObject.GetComponent<PlayerStats>();

    }

    // Update is called once per frame
    void Update()
    {
        if( hp > 0 ) 
        {
            if (player.transform.position.y < -1f)
            {
                speed = 5.0f;

                // 블렌드 트리에 전달할 파라미터의 값을 설정한다
                anim.SetFloat("Swimming Power", 1);

                if (Vector3.Distance(transform.position, player.transform.position) < 1.8f)
                {
                    anim.SetBool("GotoSwim", false);

                    anim.SetBool("Attack", true);
                    attackDelayTimer += Time.deltaTime;
                    if (attackDelayTimer >= attackDelay)
                    {
                        playerStats.GetDamage(attackDamage);
                        attackDelayTimer = 0;
                    }
                }

                else
                {
                    anim.SetBool("GotoSwim", true);

                    anim.SetBool("Attack", false);

                    attackDelayTimer = 0;

                    dirVector = player.transform.position - transform.position;
                    dirVector.Normalize();
                    transform.forward = dirVector;

                    transform.position += dirVector * Time.deltaTime * speed;
                }

            }

            else
            {
                speed = 2.0f;

                // 블렌드 트리에 전달할 파라미터의 값을 설정한다
                anim.SetFloat("Swimming Power", 0);

                if (Vector3.Distance(transform.position, nextPos) < distanceMin)
                {
                    if (DEBUG_POS)
                    {
                        print("Next Pos Gen");
                    }
                    nextPos = GenNextMove();
                }
                else
                {
                    if (DEBUG_POS)
                    {
                        print("Pos = " + transform.position);
                        print("NextPos = " + nextPos);
                    }
                    dirVector = nextPos - transform.position;
                    dirVector.Normalize();
                    transform.forward = dirVector;

                    transform.position += dirVector * Time.deltaTime * speed;
                }
            }
        }

        else if( hp <= 0 && isDead ==false)
        {
            anim.SetTrigger("Dead");
            isDead = true;
        }
    }
    public Vector3 GenNextMove()
    {
        Vector3 NextPosValue = (new Vector3(Random.Range(-radiusMax, radiusMax ), -1f, Random.Range(-radiusMax , radiusMax)));

        if (NextPosValue.x < radiusMin && NextPosValue.x >= 0)
        {
            NextPosValue.x = radiusMin;
        }
        else if (NextPosValue.x > -radiusMin && NextPosValue.x < 0)
        {
            NextPosValue.x = -radiusMin;
        }

        if (NextPosValue.z < radiusMin && NextPosValue.z >= 0)
        {
            NextPosValue.z = radiusMin;
        }
        else if (NextPosValue.z > -radiusMin && NextPosValue.z < 0)
        {
            NextPosValue.z = -radiusMin;
        }

        Vector3 NextPos = boat.transform.position + NextPosValue;
        return NextPos;
    }

    public void GetDamaged(int attackpower)
    {
        hp -= attackpower;

        if (hp > 0) 
        {
            anim.SetTrigger("Damaged");
            Damaged();
        }

    }

    void Damaged()
    {
        StartCoroutine(DamageProcess());
    }

    IEnumerator DamageProcess()
    {
        // 피격 애니메이션 재생시간만큼 기다린다
        yield return new WaitForSeconds(1.0f);
    }
}
