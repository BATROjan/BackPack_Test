using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BackPack
{
    public class CellController
    {
        private GridLayoutGroup _gridLayoutGroup;
        private List<CellView> _cellViews;
        
        public void ChangeCellGrid(int cellCount)
        {
            _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            _gridLayoutGroup.constraintCount = cellCount;
            for (int i = 0; i < _cellViews.Count; i++)
            {
                if (i < cellCount*cellCount)
                {
                    _cellViews[i].gameObject.SetActive(true);
                }
                else
                {
                    _cellViews[i].gameObject.SetActive(false);
                }
            }
        }

        public void SetData(GridLayoutGroup glg, List<CellView> cellViews)
        {
            _gridLayoutGroup = glg;
            _cellViews = cellViews;
        }
    }
}