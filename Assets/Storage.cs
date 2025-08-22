using System;
using BackPack;
using UI.BackPackUIWindow;
using UnityEngine;

namespace DefaultNamespace
{
    public class Storage : MonoBehaviour
    {
        public CellController CellController;
        
        private void Awake()
        {
            CellController = new CellController();
        }
    }
}