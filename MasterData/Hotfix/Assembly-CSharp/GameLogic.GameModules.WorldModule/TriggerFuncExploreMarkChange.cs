using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncExploreMarkChange : TriggerFunc
{
	public int ExploreType => _param.GetInt(0);

	private bool isManualTrigger => _param.GetInt(1) == 1;

	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (isManualTrigger)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Explore__exploreButtonClick>(sig_Explore__exploreButtonClick);
		}
		else
		{
			doMarkChange();
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		if (isManualTrigger)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Explore__exploreButtonClick>(sig_Explore__exploreButtonClick);
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}

	private void sig_Explore__exploreButtonClick()
	{
		doMarkChange();
	}

	private void doMarkChange()
	{
		string text = _param.GetString(0);
		if (text.IsNullOrEmpty())
		{
			return;
		}
		string[] array = text.Split('|');
		foreach (string text2 in array)
		{
			if (!text2.IsNullOrEmpty())
			{
				string[] array2 = text2.Split('=');
				if (array2.Length == 2)
				{
					int in_markId = array2[0].ToInt();
					int in_markProgress = array2[1].ToInt();
					Singleton<ExploreManager>.Get().SetMarkProgress(in_markId, in_markProgress);
				}
			}
		}
	}
}
