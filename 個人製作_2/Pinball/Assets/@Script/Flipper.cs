using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(HingeJoint))]
public class Flipper : MonoBehaviour
{
    [SerializeField] float springPower = 2000f;
    [SerializeField] float restAngle = 0f;
    [SerializeField] float pressedAngle = 50f;

    HingeJoint hinge;
    JointSpring hingeSpring;

    private void Awake()
    {
        hinge = GetComponent<HingeJoint>();
        hingeSpring = hinge.spring;

        hingeSpring.spring = springPower;
        hinge.spring = hingeSpring;
    }

    public void UpdateSpring(bool pressed)
    {
        
        var spring = hinge.spring;
        spring.targetPosition = pressed ? pressedAngle : restAngle;
        hinge.spring = spring;
    }
}