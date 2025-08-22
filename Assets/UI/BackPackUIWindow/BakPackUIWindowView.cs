using System;
using BackPack;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;

namespace UI.BackPackUIWindow
{
    public class BakPackUIWindowView : MonoBehaviour
    {
        [SerializeField] private UIButton changeButton;
        [SerializeField] private Storage storage;
        [SerializeField] private InputField cellCountField;

        private CellController CellController;
        private void Start()
        {
            changeButton.OnClick += ChangeCellGrid;
            CellController = new CellController();
        }

        private void ChangeCellGrid()
        {
            CellController = storage.CellController;
            CellController.ChangeCellGrid(int.Parse(cellCountField.text));
        }
    }
}