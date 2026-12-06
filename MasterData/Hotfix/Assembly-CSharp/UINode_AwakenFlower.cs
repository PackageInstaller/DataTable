using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using UnityEngine;

public class UINode_AwakenFlower : MonoBehaviour
{
	public UI2DSprite sprite_point;

	public UI2DSprite sprite_flower;

	public GameObject uiObj_select;

	public Transform trans_content;

	public GameObject uiObj_awakenEffect;

	private int _index;

	public void CB_Click()
	{
		Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_SelectAwakenFlower>()?.Invoke(_index);
	}

	public void RefreshSelect(bool select)
	{
		GLMisc.SetActive(uiObj_select, select);
	}

	public void RefreshData(int index)
	{
		_index = index;
	}

	public void RefreshFlower(bool active, bool current)
	{
		if (current)
		{
			GLMisc.SetColor(sprite_flower, Color.white);
			GLMisc.SetColor(sprite_point, GLMisc.Color(229, 229, 229));
		}
		else if (active)
		{
			GLMisc.SetColor(sprite_flower, CommonColor.C_FF8560);
			GLMisc.SetColor(sprite_point, GLMisc.Color(255, 80, 27));
		}
		else
		{
			GLMisc.SetColor(sprite_flower, CommonColor.C_929292);
			GLMisc.SetColor(sprite_point, GLMisc.Color(102, 102, 102));
		}
	}

	public void RefreshRedPoint(bool red)
	{
		GLMisc.SetRedPoint(trans_content, red);
	}

	public void PlayAwakenSuccessEffect()
	{
		GLMisc.SetActive(uiObj_awakenEffect, in_enable: true);
		GameTimer.Create(2f, null, () =>
		{
			GLMisc.SetActive(uiObj_awakenEffect, in_enable: false);
		});
	}
}
