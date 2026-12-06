using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_SuitEffect : MonoBehaviour
{
	private static readonly float DESC_INITIAL_HEIGHT = 32f;

	private static readonly float DESC_INTERVAL_Y = 95f;

	private static readonly int EFFECT_INTERVAL_Y = 65;

	private static readonly int GROUP_INTERVAL_Y = 10;

	[Header("套装图标")]
	public UI2DSprite uiSprite_icon;

	[Header("套装详情")]
	public Transform[] arrTrans_groupEffect = new Transform[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	public UILabel[] arrLabel_effectDesc = new UILabel[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	public void RefreshData(CompSuitGroupData comGroup)
	{
		RefreshStatus(comGroup);
		if (comGroup.Valid())
		{
			RefreshSuitGroup(comGroup);
			RefreshName(comGroup.Group.name);
			RefreshEffect(comGroup);
			ResetDescPosition();
		}
	}

	private void RefreshStatus(CompSuitGroupData comGroup)
	{
		if (comGroup.Valid())
		{
			for (int i = 0; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
			{
				if (comGroup.activeEffect >= GlobalConfig.SuitEffectStage.get_Item(i))
				{
					GLMisc.SetActive(arrTrans_groupEffect[i].gameObject, in_enable: true);
				}
				else
				{
					GLMisc.SetActive(arrTrans_groupEffect[i].gameObject, in_enable: false);
				}
			}
		}
		else
		{
			for (int j = 0; j < GlobalConfig.SUIT_GROUP_EFFECT_MAX; j++)
			{
				GLMisc.SetActive(arrTrans_groupEffect[j].gameObject, in_enable: false);
			}
		}
	}

	private void RefreshSuitGroup(CompSuitGroupData comGroup)
	{
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(comGroup.Group.icon);
	}

	private void RefreshName(string name)
	{
	}

	private void RefreshEffect(CompSuitGroupData comGroup)
	{
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(comGroup.Group);
		for (int i = 0; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			if (i >= GlobalConfig.SuitEffectStage.Count)
			{
				continue;
			}
			if (comGroup.activeEffect >= GlobalConfig.SuitEffectStage.get_Item(i))
			{
				if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
				{
					arrLabel_effectDesc[i].text = "[151416]" + suitGroupEffectText[i] + "[-]";
				}
				else
				{
					arrLabel_effectDesc[i].text = "[151416]-[-]";
				}
			}
			else if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
			{
				arrLabel_effectDesc[i].text = "[7b7b7b]" + suitGroupEffectText[i] + "[-]";
			}
			else
			{
				arrLabel_effectDesc[i].text = "[7b7b7b]-[-]";
			}
		}
	}

	public float GetPopHeight()
	{
		int num = 0;
		num += uiSprite_icon.height;
		for (int i = 0; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			if (GLMisc.GetActive(arrTrans_groupEffect[i]))
			{
				num += arrLabel_effectDesc[i].height;
				num += EFFECT_INTERVAL_Y;
			}
		}
		num += GROUP_INTERVAL_Y;
		return num;
	}

	private void ResetDescPosition()
	{
		for (int i = 1; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			Vector3 localPosition = arrTrans_groupEffect[i - 1].localPosition;
			float num = (float)arrLabel_effectDesc[i - 1].height - DESC_INITIAL_HEIGHT;
			localPosition.y -= num + DESC_INTERVAL_Y;
			arrTrans_groupEffect[i].transform.localPosition = localPosition;
		}
	}
}
