using _TevLib.ServiceLocatorSystem;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets._01.Scripts.Core
{
    [DefaultExecutionOrder(-1000)]
    public class BootStrap : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;

        private void Awake()
        {
            ServiceLocator.RegisterService<IGameManager>(gameManager);
        }

        private void OnDestroy()
        {
            ServiceLocator.UnregisterService<IGameManager>();
        }
    }
}
