using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(FirstPersonController))]
public class FirstPersonController_Input : MonoBehaviour
{
    FirstPersonController controller;
    InputSystem inputActions;
    public InventoryManager inventoryManager;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<FirstPersonController>();
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;

        inputActions = new InputSystem();
        inputActions.Player.Enable();
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void FixedUpdate()
    {
        Vector2 move = inputActions.Player.Move.ReadValue<Vector2>();
        controller.Move(move, Time.fixedDeltaTime);
        if (inputActions.Player.Inventory.WasPressedThisFrame())
        {
            inventoryManager.Inventory();
        }
    }
    private void LateUpdate()
    {
        controller.Look(inputActions.Player.Look.ReadValue<Vector2>());
    }
}
