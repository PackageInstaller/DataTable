using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.AI;

namespace CSnap.Client;

public class BaseEnemyView : AUIItemView
{
	private MonoEnemyHeadItem monoData;

	private RectTransform rectTransform;

	public int enemyId;

	private bool _isClickShowDetail;

	private EnemyData _enemyCfg;

	private bool _isSmallIcon;

	private int _iconType;

	[SerializeField]
	private UIButton _btn;

	private GameObject _enemyDetailsGO;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoEnemyHeadItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		Signals.Get<EnemyUISelectChanged>().AddListener(CheckIsSelect);
		Signals.Get<EnemyUIDetailClose>().AddListener(DetailsClose);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btn.onClick.RemoveAllListeners();
		Signals.Get<EnemyUISelectChanged>().RemoveListener(CheckIsSelect);
		Signals.Get<EnemyUIDetailClose>().RemoveListener(DetailsClose);
	}

	public bool InitEnemy(int enemyId, bool isClickShowDetail = true, bool isSmallIcon = true)
	{
		this.enemyId = enemyId;
		_isSmallIcon = isSmallIcon;
		_isClickShowDetail = isClickShowDetail;
		_enemyCfg = default;
		_enemyCfg.id = enemyId;
		_enemyCfg.monsterInsCfg = PbConfigManager.GetTables().TbMonsterInstance.Get(this.enemyId);
		if (_enemyCfg.monsterInsCfg == null)
		{
			return false;
		}
		if (isClickShowDetail)
		{
			_btn?.onClick.AddListener(OpenEnemyInfoPanel);
		}
		foreach (KeyValuePair<int, int> item in (_enemyCfg.monsterInsCfg.MonsterIcon.Count >= 2) ? _enemyCfg.monsterInsCfg.MonsterIcon.get_Item(1) : _enemyCfg.monsterInsCfg.MonsterIcon.get_Item(0))
		{
			_enemyCfg.iconCfg = PbConfigManager.GetTables().TBIcon.Get(item.Key);
			if (_enemyCfg.iconCfg == null)
			{
				return false;
			}
			_enemyCfg.isSmall = item.Value == 1;
		}
		SetIcon();
		SetIsSelect(isSelect: false);
		UIUtils.SetActive(monoData.transTag.gameObject, flag: false);
		return true;
	}

	public void SetTag(int tagTxtId = 0)
	{
		if (tagTxtId == 0)
		{
			ulong text = 0uL;
			if (_enemyCfg.monsterInsCfg.LevelType == LevelType.Boss)
			{
				text = 43009uL;
			}
			else if (_enemyCfg.monsterInsCfg.LevelType == LevelType.Elite)
			{
				text = 43008uL;
			}
			monoData.txtTag.SetText(text);
		}
		else
		{
			monoData.txtTag.SetText((ulong)tagTxtId);
		}
	}

	public bool IsBoss()
	{
		return _enemyCfg.monsterInsCfg.LevelType == LevelType.Boss;
	}

	public void SetScale(float scale)
	{
		gameObject.transform.localScale = new Vector3(scale, scale, scale);
	}

	public void SetAvailable()
	{
	}

	public void SetBG()
	{
	}

	public void SetIcon()
	{
		if (_enemyCfg.iconCfg != null && _enemyCfg.iconCfg.Id != 0)
		{
			UIUtils.SetImageAsync(_enemyCfg.iconCfg.Id, monoData.imgHead);
		}
	}

	public void SetIcon(bool isSmall)
	{
		_isSmallIcon = isSmall;
	}

	public void SetIcon(bool isSmall, Sprite sprite)
	{
	}

	public void OpenEnemyInfoPanel()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.Add(_enemyCfg.id);
		Signals.Get<EnemyUISelectChanged>().Dispatch(list);
		CollectionPool<List<int>, int>.Release(list);
		EnemyDetailParam param = new EnemyDetailParam(rectTransform, _enemyCfg.id);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("EnemyInfoPanelController", param);
	}

	private void DetailsClose()
	{
		SetIsSelect(isSelect: false);
	}

	public void SetIsSelect(bool isSelect)
	{
		monoData.imgSelelct.gameObject.SetActive(isSelect);
	}

	public void CheckIsSelect(List<int> enemyIdList)
	{
		bool isSelect = false;
		for (int i = 0; i < enemyIdList.Count; i++)
		{
			if (_enemyCfg.id == enemyIdList.get_Item(i))
			{
				isSelect = true;
			}
		}
		SetIsSelect(isSelect);
	}
}
