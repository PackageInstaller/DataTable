using System.Collections.Generic;
using App.GameLogic.Controller;
using GameLogic.Helper;
using UnityEngine;

public class UICtrl_gachaList : MonoBehaviour
{
	public List<UIComponent_Gacha> _listComponent = new List<UIComponent_Gacha>();

	public UIComponent_Gacha _oneComp;

	public void RefreshData(List<GachaCardInfo> gachaCardInfos)
	{
		if (gachaCardInfos.Count == 1)
		{
			_oneComp.InitData(gachaCardInfos.get_Item(0));
			for (int i = 0; i < _listComponent.Count; i++)
			{
				GLMisc.SetActive(_listComponent.get_Item(i), in_enable: false);
			}
			GLMisc.SetActive(_oneComp.transform, in_enable: true);
		}
		else
		{
			updateUI(gachaCardInfos);
			GLMisc.SetActive(_oneComp.transform, in_enable: false);
		}
	}

	private void updateUI(List<GachaCardInfo> gachaCardInfos)
	{
		for (int i = 0; i < gachaCardInfos.Count; i++)
		{
			createComponent(gachaCardInfos.get_Item(i), i);
		}
	}

	public void PlayAnim()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).PlayRarityAnim();
		}
		_oneComp.PlayRarityAnim();
	}

	public void PlayPieceAnim()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).PlayPieceAnim();
		}
		_oneComp.PlayPieceAnim();
	}

	private void createComponent(GachaCardInfo gachaCardInfo, int index)
	{
		if (index < _listComponent.Count)
		{
			UIComponent_Gacha uIComponent_Gacha = _listComponent.get_Item(index);
			if (!(uIComponent_Gacha == null))
			{
				uIComponent_Gacha.InitData(gachaCardInfo);
				GLMisc.SetActive(uIComponent_Gacha.transform, in_enable: true);
			}
		}
	}
}
