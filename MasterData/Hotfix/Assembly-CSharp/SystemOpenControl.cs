using System.Text.RegularExpressions;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class SystemOpenControl : MonoBehaviour
{
	public EnumDisplay SystemDisplay;

	public EnumSystemOpen SystemOpen;

	public bool NotifyInsteadHide;

	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	public UILabel uiLabel_lock;

	private GameObject _newAddChildObj;

	private BoxCollider _bcAtMe;

	private bool _inited;

	private bool _open;

	private void Awake()
	{
		Init();
	}

	private void LateUpdate()
	{
		Refresh();
	}

	public void Init()
	{
		if (_inited)
		{
			return;
		}
		_inited = true;
		if (uiLabel_lock != null)
		{
			string text = Singleton<SystemOpenManager>.Get().GetCloseNotifyText(SystemOpen);
			if (SystemOpen == EnumSystemOpen.Dispatch)
			{
				text = SpecialHandleNotify(text);
			}
			uiLabel_lock.text = text;
		}
		bool flag = Singleton<SystemOpenManager>.Get().IsSystemOpen(SystemOpen);
		if (!flag)
		{
			_newAddChildObj = new GameObject();
			Misc.SetParent(_newAddChildObj.transform, transform);
			_newAddChildObj.name = "SystemOpenAddedNode";
			if (transform.childCount > 0)
			{
				for (int num = transform.childCount - 1; num >= 0; num--)
				{
					Transform child = transform.GetChild(num);
					if (child != _newAddChildObj.transform && child.name != "RedPoint")
					{
						child.parent = _newAddChildObj.transform;
					}
				}
			}
		}
		_bcAtMe = GetComponent<BoxCollider>();
		setNewAddChildOpenStatus(flag, in_first: true);
	}

	private string SpecialHandleNotify(string notify)
	{
		string text = notify;
		string pattern = "N-\\d+-\\d+";
		Match match = Regex.Match(notify, pattern);
		if (match.Success)
		{
			text = text.Insert(match.Index, "\n");
		}
		return text;
	}

	public void Refresh()
	{
		if (_inited && !(_newAddChildObj == null) && !_open)
		{
			bool in_open = Singleton<SystemOpenManager>.Get().IsSystemOpen(SystemOpen);
			setNewAddChildOpenStatus(in_open, in_first: false);
		}
	}

	private void setNewAddChildOpenStatus(bool in_open, bool in_first)
	{
		if (_open == in_open && !in_first)
		{
			return;
		}
		if (!NotifyInsteadHide)
		{
			if (_newAddChildObj != null)
			{
				GLMisc.SetActive(_newAddChildObj, in_open);
			}
		}
		else
		{
			if (!in_open)
			{
				if (SystemDisplay == EnumDisplay.UI_City)
				{
					InteractiveObject component = gameObject.GetComponent<InteractiveObject>();
					if (component != null)
					{
						component.SetSystemOpen(in_open);
					}
				}
				else if (_newAddChildObj != null && _newAddChildObj.GetComponent<BoxCollider>() == null)
				{
					Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(_newAddChildObj.transform);
					BoxCollider boxCollider = _newAddChildObj.AddComponent<BoxCollider>();
					if (boxCollider != null)
					{
						if (_bcAtMe != null)
						{
							boxCollider.center = _bcAtMe.center;
							boxCollider.size = _bcAtMe.size;
						}
						else
						{
							boxCollider.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
							boxCollider.size = new Vector3(bounds.size.x, bounds.size.y, 1f);
						}
					}
					UIWidget uIWidget = _newAddChildObj.SafeAddComponent<UIWidget>();
					if (uIWidget != null)
					{
						uIWidget.width = 2;
						uIWidget.height = 2;
						uIWidget.depth = 100;
					}
					UIEventTrigger uIEventTrigger = _newAddChildObj.SafeAddComponent<UIEventTrigger>();
					if (uIEventTrigger != null)
					{
						uIEventTrigger.onClick.Add(new EventDelegate(callBack_notOpenNotify));
					}
				}
			}
			else if (SystemDisplay == EnumDisplay.UI_City)
			{
				InteractiveObject component2 = gameObject.GetComponent<InteractiveObject>();
				if (component2 != null)
				{
					component2.SetSystemOpen(in_open);
				}
			}
			else if (_newAddChildObj != null)
			{
				BoxCollider component3 = _newAddChildObj.GetComponent<BoxCollider>();
				if (component3 != null)
				{
					Object.DestroyImmediate(component3);
				}
			}
			if (uiObj_active != null)
			{
				GLMisc.SetActive(uiObj_active, in_open);
			}
			if (uiObj_inactive != null)
			{
				GLMisc.SetActive(uiObj_inactive, !in_open);
			}
		}
		if (_bcAtMe != null && SystemDisplay != EnumDisplay.UI_City && _bcAtMe.enabled != in_open)
		{
			_bcAtMe.enabled = in_open;
		}
		if (!in_first)
		{
			Singleton<SignalManager>.Get().Find<Signal_Player__NewSystemOpened>()?.Invoke((int)SystemOpen);
		}
		_open = in_open;
	}

	public void NotifySystemNotOpen()
	{
		callBack_notOpenNotify();
	}

	private void callBack_notOpenNotify()
	{
		string closeNotifyText = Singleton<SystemOpenManager>.Get().GetCloseNotifyText(SystemOpen);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContentText>(new object[1] { closeNotifyText });
	}
}
