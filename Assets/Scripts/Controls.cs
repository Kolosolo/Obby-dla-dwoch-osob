// GENERATED AUTOMATICALLY FROM 'Assets/Controls.inputactions'
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class Controls : IInputActionCollection, IDisposable
{
    public InputActionAsset asset { get; }
    public Controls()
    {
        asset = InputActionAsset.FromJson("{\"name\":\"Controls\",\"maps\":[{\"name\":\"Player\",\"id\":\"00000000-0000-0000-0000-000000000000\",\"actions\":[{\"name\":\"Look\",\"type\":\"Value\",\"id\":\"00000000-0000-0000-0000-000000000001\",\"expectedControlType\":\"Vector2\",\"processors\":\"\",\"interactions\":\"\"}],\"bindings\":[{\"name\":\"\",\"id\":\"00000000-0000-0000-0000-000000000002\",\"path\":\"<Mouse>/delta\",\"interactions\":\"\",\"processors\":\"\",\"groups\":\"\",\"action\":\"Look\",\"isComposite\":false,\"isPartOfComposite\":false}]}],\"controlSchemes\":[ ]}");
        // Player
        m_Player = asset.FindActionMap("Player", throwIfNotFound: true);
        m_Player_Look = m_Player.FindAction("Look", throwIfNotFound: true);
    }

    public void Dispose()
    {
        UnityEngine.Object.Destroy(asset);
    }

    // Player
    private readonly InputActionMap m_Player;
    private IPlayerActions m_PlayerActionsCallbackInterface;
    private readonly InputAction m_Player_Look;
    public struct PlayerActions
    {
        private Controls m_Wrapper;
        public PlayerActions(Controls wrapper) { m_Wrapper = wrapper; }
        public InputAction @Look => m_Wrapper.m_Player_Look;
        public InputActionMap Get() { return m_Wrapper.m_Player; }
        public void Enable() { Get().Enable(); }
        public void Disable() { Get().Disable(); }
        public bool enabled => Get().enabled;
        public static implicit operator InputActionMap(PlayerActions set) { return set.Get(); }
        public void SetCallbacks(IPlayerActions instance)
        {
            if (m_Wrapper.m_PlayerActionsCallbackInterface != null)
            {
                @Look.started -= m_Wrapper.m_PlayerActionsCallbackInterface.OnLook;
                @Look.performed -= m_Wrapper.m_PlayerActionsCallbackInterface.OnLook;
                @Look.canceled -= m_Wrapper.m_PlayerActionsCallbackInterface.OnLook;
            }
            m_Wrapper.m_PlayerActionsCallbackInterface = instance;
            if (instance != null)
            {
                @Look.started += instance.OnLook;
                @Look.performed += instance.OnLook;
                @Look.canceled += instance.OnLook;
            }
        }
    }
    public PlayerActions @Player => new PlayerActions(this);
    public interface IPlayerActions
    {
        void OnLook(InputAction.CallbackContext context);
    }
    public void Enable() { asset.Enable(); }
    public void Disable() { asset.Disable(); }
    public bool enabled => asset.enabled;
    public InputBinding? bindingMask
    {
        get => asset.bindingMask;
        set => asset.bindingMask = value;
    }
    public ReadOnlyArray<InputDevice>? devices
    {
        get => asset.devices;
        set => asset.devices = value;
    }
    public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;
    public bool Contains(InputAction action)
    {
        return asset.Contains(action);
    }
    public IEnumerator<InputAction> GetEnumerator()
    {
        return asset.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    public void Enable(InputActionMap map) { map.Enable(); }
    public void Disable(InputActionMap map) { map.Disable(); }
}
