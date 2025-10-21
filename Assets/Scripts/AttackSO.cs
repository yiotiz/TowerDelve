using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks/Normal Attack")]
public class AttackSO : ScriptableObject
{
    public AnimatorOverrideController animatorOv;
    public float damage;

    [Header("Effects")]
    public AudioClip swingSFX;
    public GameObject swingVFX;
}
