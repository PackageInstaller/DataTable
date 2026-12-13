using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterInnerUpgradeUITipsController : UIControllerBase
{
	private CharacterInnerUpgradeSuccController m_successCtrl;

	private CharacterInnerUpgradeWeaponTipController m_resultCtrl;

	private CharacterInnerOneKeyUpgradeSuccController m_oneKeyResultCtrl;

	private CharacterInnerAwakenSkillSuccController m_awakenSkillSuccessCtrl;

	private ReinforceGetUICtrl m_reinforceSkillSuccCtrl;

	private string InnerResultRes = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiResultUIPrefab.prefab";

	private string InnerSuccessRes = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/HuaYunSucceedUIPrefab.prefab";

	private string InnerAllKeySuccessRes = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiResultUIPrefabNew.prefab";

	private string AwakenSkillSuccessRes = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/WuNeiSkillAwakenedUIPrefab.prefab";

	private string ReinforceSkillSuccRes = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/YuanXIJueXueUIPrefab.prefab";

	private CharacterInnerUpgradeSuccController successCtrl
	{
		get
		{
			if (null == m_successCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(InnerSuccessRes), transform);
				m_successCtrl = GameObjectUtility.AddControllerToGameObject<CharacterInnerUpgradeSuccController>(gameObject);
				gameObject.transform.SetAsLastSibling();
			}
			return m_successCtrl;
		}
	}

	private CharacterInnerUpgradeWeaponTipController resultCtrl
	{
		get
		{
			if (null == m_resultCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(InnerResultRes), transform);
				m_resultCtrl = GameObjectUtility.AddControllerToGameObject<CharacterInnerUpgradeWeaponTipController>(gameObject);
				gameObject.transform.SetAsLastSibling();
			}
			return m_resultCtrl;
		}
	}

	private CharacterInnerOneKeyUpgradeSuccController oneKeyResultCtrl
	{
		get
		{
			if (null == m_oneKeyResultCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(InnerAllKeySuccessRes), transform);
				m_oneKeyResultCtrl = GameObjectUtility.AddControllerToGameObject<CharacterInnerOneKeyUpgradeSuccController>(gameObject);
				gameObject.transform.SetAsLastSibling();
			}
			return m_oneKeyResultCtrl;
		}
	}

	private CharacterInnerAwakenSkillSuccController awakenSkillSuccessCtrl
	{
		get
		{
			if (null == m_awakenSkillSuccessCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(AwakenSkillSuccessRes), transform);
				m_awakenSkillSuccessCtrl = GameObjectUtility.AddControllerToGameObject<CharacterInnerAwakenSkillSuccController>(gameObject);
				gameObject.transform.SetAsLastSibling();
			}
			return m_awakenSkillSuccessCtrl;
		}
	}

	private ReinforceGetUICtrl reinforceSkillSuccCtrl
	{
		get
		{
			if (null == m_reinforceSkillSuccCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ReinforceSkillSuccRes), transform);
				m_reinforceSkillSuccCtrl = GameObjectUtility.AddControllerToGameObject<ReinforceGetUICtrl>(gameObject);
				gameObject.transform.SetAsLastSibling();
			}
			return m_reinforceSkillSuccCtrl;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ShowResult(ENInnerPipeLineMaskType _1, object _1, int _1, Action _1 = null)
	{
		resultCtrl.StateCtrl.SetToUIStateExtra("Show");
		resultCtrl.UpdateView(_1, _1, _1, _1);
	}

	public void ShowOneKeyResult(int _1, ConfigDataInnerPowerUnitInfo _1, ConfigDataInnerPowerUnitInfo _1, Action _1 = null)
	{
		oneKeyResultCtrl.StateCtrl.SetToUIStateExtra("Show");
		oneKeyResultCtrl.UpdateView(_1, _1, _1, _1);
	}

	public void ShowSuccessPanel(int _1, ConfigDataInnerPowerUnitInfo _1, ConfigDataInnerPowerUnitInfo _1, Action<ConfigDataInnerPowerUnitInfo> _1 = null)
	{
		successCtrl.UpdateView(_1, _1, _1, _1);
	}

	public void ShowAwakenSkillSuccessPanel(int _1, int _1, int _1, SkillTypeEnum _1)
	{
		awakenSkillSuccessCtrl.UpdateView(_1, _1, _1, _1);
	}

	public void ShowReinforceSkillSuccPanel(int _1, int _1)
	{
		reinforceSkillSuccCtrl.UpdateView(_1, _1);
	}
}
