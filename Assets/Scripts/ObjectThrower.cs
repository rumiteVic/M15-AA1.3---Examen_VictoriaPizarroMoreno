using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ObjectThrower : MonoBehaviour
{
    [System.Serializable]
    public struct ThrowableObject
    {
        public GameObject obj;
        public CanvasGroup selector;
    }
    [SerializeField]
    ThrowableObject[] objects;
    public int selected;
    public Image forceIndicator;
    public float force;
    public float forceMin;
    public float forceMax;
    public float forceSpeed;
    public float distance = 1;
    public InputSystem inputActions;
    private void Start()
    {
        inputActions = new InputSystem();
        inputActions.Player.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.Fire2.IsPressed())
        {
            force += forceSpeed * Time.deltaTime;
            forceIndicator.fillAmount = Mathf.InverseLerp(forceMin, forceMax, force);
            if (force < forceMin)
            {
                force = forceMin;
                forceSpeed *= -1;
            }
            if (force > forceMax)
            {
                force = forceMax;
                forceSpeed *= -1;
            }
        }
        else if (inputActions.Player.Fire2.WasReleasedThisFrame())
        {
            GameObject temp = Instantiate(objects[selected].obj, transform.position + transform.forward * distance, transform.rotation);
            temp.GetComponent<Rigidbody>().AddForce(transform.forward * force, ForceMode.VelocityChange);
            force = forceMin;
            forceIndicator.fillAmount = 0f;
        }
        else
        {
            selected += (int)inputActions.Player.Scroll.ReadValue<Vector2>().y;
            if(selected >= objects.Length)
            {
                selected = 0;
            }
            if(selected < 0)
            {
                selected = objects.Length - 1;
            }
            for (int i = 0; i < objects.Length; i++)
            {
                if(i != selected)
                {
                    objects[i].selector.alpha = 0;
                }
                else
                {
                    objects[i].selector.alpha = 1;
                }
            }
        }
    }
}
