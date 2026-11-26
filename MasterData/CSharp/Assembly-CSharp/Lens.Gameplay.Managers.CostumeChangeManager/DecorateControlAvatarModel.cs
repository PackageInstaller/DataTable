using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class DecorateControlAvatarModel : AvatarModelBase
{
	public bool clothesInitialed;

	public ClothesControl m_clothesControl;

	private HashSet<Transform> m_temp;

	public override string modelName => "DecorateControlAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public override void OnInitialize()
	{
		if (sData.addition.effectNodes.Count > 0)
		{
			avatar.modelControl.renderBev.AddEnableListener(OnValueChanged_Enable);
			TryFill();
		}
	}

	public override void OnDestroy()
	{
	}

	public void OnValueChanged_Enable(bool curVal, bool preVal)
	{
		ShowOrHideAdditionEffect(curVal);
	}

	public void InitClothesCtrl()
	{
		if (!clothesInitialed)
		{
			m_clothesControl = new ClothesControl(avatar.modelControl as IModel, avatar);
			clothesInitialed = true;
		}
	}

	public void AddClothes(ClothesData clothesData)
	{
		if (clothesInitialed)
		{
			m_clothesControl.AddClothes(clothesData);
		}
	}

	public void ClearAllClothes()
	{
		if (clothesInitialed)
		{
			m_clothesControl.ClearAllClothes();
		}
	}

	public void ShowOrHideAdditionEffect(bool showOrHide)
	{
		if (sData.addition.effectNodes.Count == 0)
		{
			return;
		}
		TryFill();
		foreach (Transform effectNode in sData.addition.effectNodes)
		{
			if (m_temp.Contains(effectNode) && (bool)effectNode)
			{
				effectNode.gameObject.ActiveTrans(showOrHide);
			}
		}
	}

	private void TryFill()
	{
		if (m_temp != null)
		{
			return;
		}
		m_temp = new HashSet<Transform>();
		foreach (Transform effectNode in sData.addition.effectNodes)
		{
			if ((bool)effectNode && effectNode.gameObject.activeSelf)
			{
				m_temp.Add(effectNode);
			}
		}
	}
}
