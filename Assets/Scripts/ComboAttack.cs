using System.Collections.Generic;
using UnityEngine;

public class ComboAttack : MonoBehaviour
{
    public List<AttackSO> combo;
    float lastclickedTime;
    float lastComboEnd;
    int comboCounter;

    Animator anim;
    [SerializeField] SwordLogic swordLogic;

    AudioSource audioSource;

    private void Start()
    {
        anim = GetComponent<Animator>();
        swordLogic = GetComponentInChildren<SwordLogic>();
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            Attack();

        ExitAttack();
    }

    void Attack()
    {
        if (Time.time - lastComboEnd > 0.2f && comboCounter < combo.Count)
        {
            CancelInvoke("EndCombo");

            if (Time.time - lastclickedTime >= 0.2f)
            {
                anim.runtimeAnimatorController = combo[comboCounter].animatorOv;
                anim.Play("Attack", 0, 0);

                // Set damage on sword
                swordLogic.damage = combo[comboCounter].damage;

                // --- SFX ---
                if (combo[comboCounter].swingSFX != null)
                {
                    audioSource.PlayOneShot(combo[comboCounter].swingSFX, 0.4f);
                }

                // --- VFX ---
                if (combo[comboCounter].swingVFX != null)
                {
                    GameObject vfx = Instantiate(
                        combo[comboCounter].swingVFX,
                        swordLogic.transform.position,
                        swordLogic.transform.rotation
                    );
                    Destroy(vfx, 2f); // Clean up after 2 seconds
                }

                comboCounter++;
                lastclickedTime = Time.time;

                if (comboCounter >= combo.Count)
                    comboCounter = 0;
            }
        }
    }

    void ExitAttack()
    {
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9 &&
            anim.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
        {
            Invoke("EndCombo", 1);
        }
    }

    void EndCombo()
    {
        comboCounter = 0;
        lastComboEnd = Time.time;
    }

    // Called by animation events
    public void damageTrue() => swordLogic?.EnableTriggerBox();
    public void damageFalse() => swordLogic?.DisableTriggerBox();
}
