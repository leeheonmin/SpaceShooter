using System.Collections;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    const float FADE_LENGTH = 0.25f;
    const float CONPARE_FLOAT = 0.1f;

    [SerializeField] private Transform tr;
    [SerializeField] private Animation anim;
    [SerializeField] private MonoBehaviour fireController;

    public float moveSpeed = 10.0f;
    public float turnSpeed = 80.0f;

    private readonly float initHp = 100.0f;
    public float currHp;

    public delegate void PlayerDieHandler();
    public static event PlayerDieHandler OnPlayerDie;

    IEnumerator Start()
    {
        currHp = initHp;
        tr = transform;
        anim = GetComponent<Animation>();

        anim.Play("Idle");

        turnSpeed = 0.0f;
        yield return new WaitForSeconds(0.3f);
        turnSpeed = 80.0f;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        float r = Input.GetAxis("Mouse X");

        Vector3 moveDir = (Vector3.forward * v) + (Vector3.right * h);
        tr.Translate(moveDir.normalized * Time.deltaTime * moveSpeed);
        tr.Rotate(Vector3.up * turnSpeed * Time.deltaTime * r);

        PlayerAnim(h, v);
    }

    void PlayerAnim(float h, float v)
    {
        if (v >= CONPARE_FLOAT)
            anim.CrossFade("RunF", FADE_LENGTH);
        else if (v <= -CONPARE_FLOAT)
            anim.CrossFade("RunB", FADE_LENGTH);
        else if (h >= CONPARE_FLOAT)
            anim.CrossFade("RunR", FADE_LENGTH);
        else if (h <= -CONPARE_FLOAT)
            anim.CrossFade("RunL", FADE_LENGTH);
        else
            anim.CrossFade("Idle", FADE_LENGTH);
    }

    void OnTriggerEnter(Collider coll)
    {
        if (currHp <= 0.0f || !coll.CompareTag("PUNCH"))
            return;

        // 주먹이 속한 몬스터의 상태를 확인한다.
        MonsterCtrl monster = coll.GetComponentInParent<MonsterCtrl>();
        if (monster == null || monster.state == MonsterCtrl.State.DIE || monster.isDie)
            return;

        currHp = Mathf.Max(0.0f, currHp - 10.0f);
        Debug.Log($"Player HP = {currHp} / {initHp}");

        if (currHp == 0.0f)
            PlayerDie();
    }

    void PlayerDie()
    {
        Debug.Log("Player Die!");

        if (fireController != null)
        {
            fireController.enabled = false;
            fireController.StopAllCoroutines();
            fireController.CancelInvoke();
        }

        OnPlayerDie?.Invoke();
    }
}