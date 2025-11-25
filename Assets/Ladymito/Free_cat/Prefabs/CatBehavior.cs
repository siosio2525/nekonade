using UnityEngine;

public class CatRandomMotion : MonoBehaviour
{
    public Animator animator;

    float timer;
    float nextActionTime;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    void Start()
    {
        // 猫ごとに開始タイミングをランダムにずらす
        timer = Random.Range(0f, 1.5f);

        // 次の行動までの時間もランダム
        nextActionTime = Random.Range(1f, 4f);

        // 最初の行動もバラけるようにランダムで選ぶ
        PlayRandomAnimation();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextActionTime)
        {
            PlayRandomAnimation();

            nextActionTime = Random.Range(1f, 4f);
            timer = 0f;
        }
    }

    void PlayRandomAnimation()
    {
        // 0〜2 の3つのアニメをランダム
        int r = Random.Range(0, 3);

        switch (r)
        {
            case 0: animator.SetTrigger("SitTrigger"); break;
            case 1: animator.SetTrigger("WalkTrigger"); break;
            case 2: animator.SetTrigger("MiauTrigger"); break;
        }

        // 次のアニメまでの時間も猫ごとに変動を加える
        nextActionTime = Random.Range(1f, 3f) + Random.Range(0f, 1f);
    }
}
