using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordDicItemUIController : UIControllerBase
{
	private const string m_normalStateName = "NormalFont";

	private const string m_lockStateName = "LockedFont";

	private const string m_dragStateName = "SelectFont";

	private const string m_usedStateName = "UsedFont";

	private const string m_rightStateName = "RightFont";

	private const string m_wrongStateName = "LockFont";

	private int m_wordId;

	private int m_index;

	private bool m_unlock;

	private CrosswordDragCtrl m_dragCtrl;

	[AutoBind("./FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public RectTransform Rect => gameObject.GetComponent<RectTransform>();

	public int Index => m_index;

	public int WordId => m_wordId;

	public event Action<int> EventOnItemClick;

	public event Action<int> EventOnItemDragStart;

	public event Action<Vector2> EventOnItemDragEnd;

	public event Action<Vector2> EventOnItemDragging;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.AddComponent<CrosswordDragCtrl>();
	}

	public void InitEvent()
	{
		m_dragCtrl = gameObject.GetComponent<CrosswordDragCtrl>();
		m_dragCtrl.InitDragEvent(OnButtonDragStart, OnButtonDragging, OnButtonDragEnd, OnButtonClick);
	}

	public void Init(int _1, int _1, bool _1)
	{
		m_wordId = _1;
		m_index = _1;
		m_unlock = _1;
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(_1);
		if (configDataCrosswordDictionaryInfo != null)
		{
			m_text.SetTextSafely(configDataCrosswordDictionaryInfo.WordStr);
		}
	}

	public void UpdateItem(bool _1, bool _1, bool _1, bool _1)
	{
		if (!m_unlock)
		{
			m_stateCtrl.SetToUIStateExtra("LockedFont");
		}
		else if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("SelectFont");
		}
		else if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("RightFont");
		}
		else if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("LockFont");
		}
		else if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("UsedFont");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("NormalFont");
		}
	}

	private void OnButtonClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_index);
		}
	}

	private void OnButtonDragStart()
	{
		if (EventOnItemDragStart != null)
		{
			EventOnItemDragStart(m_index);
		}
	}

	private void OnButtonDragging(Vector2 _1)
	{
		if (EventOnItemDragging != null)
		{
			EventOnItemDragging(_1);
		}
	}

	private void OnButtonDragEnd(Vector2 _1)
	{
		if (EventOnItemDragEnd != null)
		{
			EventOnItemDragEnd(_1);
		}
	}
}
