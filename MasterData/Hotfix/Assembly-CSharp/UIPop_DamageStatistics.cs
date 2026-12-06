using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_DamageStatistics : UIBase
{
	private static readonly int STATISTICS_COUNT = 3;

	public GameObject[] arrObj_character = new GameObject[STATISTICS_COUNT];

	public GameObject[] arrObj_mvp = new GameObject[STATISTICS_COUNT];

	public UI2DSprite[] arrSprite_portrait = new UI2DSprite[STATISTICS_COUNT];

	public UILabel[] arrLabel_name = new UILabel[STATISTICS_COUNT];

	public UILabel[] arrLabel_damage = new UILabel[STATISTICS_COUNT];

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DamageStatistics_RefreshData>(CallBack_RefreshData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DamageStatistics_RefreshData>(CallBack_RefreshData);
	}

	private void CallBack_RefreshData(List<(Character, long)> listStatistics)
	{
		if (listStatistics != null)
		{
			for (int i = 0; i < arrObj_character.Length; i++)
			{
				if (i < listStatistics.Count)
				{
					var (character, num) = listStatistics.get_Item(i);
					GLMisc.SetActive(arrObj_character[i], in_enable: true);
					if (character != null)
					{
						arrSprite_portrait[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(character.Data.icon);
						arrLabel_name[i].text = character.Data.name;
						arrLabel_damage[i].text = num.ToString();
					}
				}
				else
				{
					GLMisc.SetActive(arrObj_character[i], in_enable: false);
				}
			}
			long num2 = 0L;
			int num3 = 0;
			for (int j = 0; j < listStatistics.Count; j++)
			{
				long item = listStatistics.get_Item(j).Item2;
				if (item > num2)
				{
					num2 = item;
					num3 = j;
				}
			}
			for (int k = 0; k < arrObj_mvp.Length; k++)
			{
				GLMisc.SetActive(arrObj_mvp[k], k == num3);
			}
		}
		else
		{
			for (int l = 0; l < arrObj_character.Length; l++)
			{
				GLMisc.SetActive(arrObj_character[l], in_enable: false);
			}
		}
	}
}
