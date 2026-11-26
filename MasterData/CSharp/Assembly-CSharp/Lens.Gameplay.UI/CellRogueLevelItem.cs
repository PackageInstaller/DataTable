using System;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueLevelItem : UIModule
{
	private RectTransform rectLock;

	private RectTransform rectUnlock;

	private RectTransform rectSelected;

	private LTextMeshProUGUI txtLevel;

	private LTextMeshProUGUI txtLevelName;

	private LButton btnSelect;

	private Tweener tweener;

	private int tableID;

	private bool stateLock;

	private bool stateSelect;

	public Action<CellRogueLevelItem> OnClickItem;

	public int TableID
	{
		get
		{
			return tableID;
		}
		set
		{
			tableID = value;
		}
	}

	public bool StateLock
	{
		get
		{
			return stateLock;
		}
		set
		{
			stateLock = value;
			rectLock.gameObject.SetActive(stateLock);
			rectUnlock.gameObject.SetActive(!stateLock);
		}
	}

	public bool StateSelect
	{
		get
		{
			return stateSelect;
		}
		set
		{
			if (!StateLock && stateSelect != value)
			{
				stateSelect = value;
				if (stateSelect)
				{
					LerpWidth(rectSelected, 0f, 500f);
				}
				else
				{
					LerpWidth(rectSelected, 500f, 0f);
				}
			}
		}
	}

	public string TextLevel
	{
		get
		{
			return txtLevel.text;
		}
		set
		{
			txtLevel.text = value;
		}
	}

	public string TextLevelName
	{
		get
		{
			return txtLevelName.text;
		}
		set
		{
			txtLevelName.text = value;
		}
	}

	public override void Created()
	{
		rectLock = bind.GetComponent<RectTransform>("rectLock");
		rectUnlock = bind.GetComponent<RectTransform>("rectUnlock");
		rectSelected = bind.GetComponent<RectTransform>("rectSelected");
		txtLevel = bind.GetComponent<LTextMeshProUGUI>("txtLevel");
		txtLevelName = bind.GetComponent<LTextMeshProUGUI>("txtLevelName");
		btnSelect = bind.GetComponent<LButton>("btnSelect");
		btnSelect.onClick.AddListener(OnClick_Select);
	}

	public override void Destroy()
	{
		btnSelect.onClick.RemoveAllListeners();
		if (tweener != null)
		{
			tweener.Kill();
		}
		base.Destroy();
	}

	private void OnClick_Select()
	{
		OnClickItem?.Invoke(this);
	}

	private void LerpWidth(RectTransform rect, float start, float end)
	{
		float duration = Mathf.Abs((end - rect.rect.width) / (end - start)) * 0.5f;
		if (tweener != null)
		{
			tweener.Kill();
		}
		tweener = rect.DOSizeDelta(new Vector2(end, rect.rect.height), duration);
	}
}
