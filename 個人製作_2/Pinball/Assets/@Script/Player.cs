using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class Player_Action : MonoBehaviour
    {
        [Header("操作オプション")]
        [SerializeField] Key flipper_LKey = Key.Z;
        [SerializeField] Key flipper_RKey = Key.X;
        [SerializeField] Key shakeKey = Key.R;

#if UNITY_EDITOR
        [Header("操作オプション(DEBUG)")]
        [SerializeField] Key spone = Key.Space;
#endif
        [SerializeField] private Flipper flipper_L;
        [SerializeField] private Flipper flipper_R;
        [SerializeField] private Shake shake;

        private readonly Dictionary<Key, Action<bool>> holdAction = new(); // 状態を毎回反映
        private readonly Dictionary<Key, Action> pressAction = new();      // 押した瞬間だけ
        //------------------------------------------//


        private void Awake()
        {
            holdAction[flipper_LKey] = pressed  => flipper_L.UpdateSpring(pressed);
            holdAction[flipper_RKey] = pressed => flipper_R.UpdateSpring(pressed);
            pressAction[shakeKey] = () => shake.Shaking();
        }
        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            foreach (var pair in pressAction)
            {
                if (kb[pair.Key].wasPressedThisFrame) pair.Value.Invoke();
            }
        }
        private void FixedUpdate()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            foreach (var pair in holdAction)
            {
                pair.Value.Invoke(kb[pair.Key].isPressed);
            }
        }
    }

    public class Pointer : MonoBehaviour
    {
        [SerializeField] private static int nowPoint = 0;
        public static int NowPoint { get { return nowPoint; } }

        //------------------------------------------------//

        public static void AddPoint(int value, Vector3 hitPosition)
        {
            if (PopupManager.Instance != null)
            {
                PopupManager.Instance.ShowDamage(hitPosition, value, false);
                nowPoint += value;
            }
        }
    }
}

