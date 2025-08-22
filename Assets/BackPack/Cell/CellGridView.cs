using System;
using System.Linq;
using DefaultNamespace;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace BackPack
{
    public class CellGridView : MonoBehaviour
    {
        [SerializeField] private GridLayoutGroup gridLayoutGroup;
        [SerializeField] private Storage storage;
        [SerializeField] private CellView[] cellViews;

        private CellController CellController;
        private void Awake()
        {
            CellController = storage.CellController;
            CellController.SetData(gridLayoutGroup, cellViews.ToList());
        }
    }
}