using System;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TElement_formula : IFormulaTable
{
	public enum TargetType
	{
		none,
		self,
		target,
		source,
		sourceplayer
	}

	public enum ItemType
	{
		function,
		entityVariable,
		logicOperator,
		elementVariable,
		constVariable
	}

	[Serializable]
	public struct FormulaItem : IFormulaItem
	{
		public ItemType elementType;

		public TargetType targetType;

		public int typeInt;

		public int prefix;

		public MyFloat customMyFloat;

		public int customInt;

		public bool isFilter;

		int IFormulaItem.targetType => (int)targetType;

		int IFormulaItem.elementType => (int)elementType;

		int IFormulaItem.typeInt => typeInt;

		int IFormulaItem.customInt => customInt;

		float IFormulaItem.customMyFloat => customMyFloat;

		float IFormulaItem.prefix => prefix;

		bool IFormulaItem.isFilter => isFilter;
	}

	public int id;

	public FormulaItem[] formula;

	public int[] usedEntityProperty;

	private IFormulaItem[] _formulaItems;

	int IFormulaTable.id => id;

	IFormulaItem[] IFormulaTable.formula => _formulaItems;

	public void Convert()
	{
		if (_formulaItems == null && formula != null)
		{
			_formulaItems = new IFormulaItem[formula.Length];
			for (int i = 0; i < formula.Length; i++)
			{
				_formulaItems[i] = formula[i];
			}
		}
	}
}
