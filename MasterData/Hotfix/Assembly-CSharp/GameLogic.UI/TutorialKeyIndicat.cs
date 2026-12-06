using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class TutorialKeyIndicat : MonoBehaviour
{
	private enum enumDotType
	{
		Dot = 1,
		Bar
	}

	private static readonly int _MAX_EACH_TYPE = 4;

	private static readonly int _INTERVAL_INDICATE = 50;

	public GameObject[] uiArrObj_dot = new GameObject[_MAX_EACH_TYPE];

	public UI2DSprite[] uiArrSprite_dot = new UI2DSprite[_MAX_EACH_TYPE];

	public GameObject[] uiArrObj_barBg = new GameObject[_MAX_EACH_TYPE];

	public UI2DSprite[] uiArrSprite_bar = new UI2DSprite[_MAX_EACH_TYPE];

	public GameObject[] uiArrObj_barDot = new GameObject[_MAX_EACH_TYPE];

	public UI2DSprite[] uiArrSprite_barDot = new UI2DSprite[_MAX_EACH_TYPE];

	public Transform uiTrans_nowNotify;

	public Transform uiTrans_content;

	private List<enumDotType> _listIndicate = new List<enumDotType>();

	private int _nowIndicateIndex;

	private enumDotType _nowType = enumDotType.Dot;

	private float _BarFillTime = 1f;

	private bool _isFinish;

	private UI2DSprite _bar;

	private GameObject _barDot;

	private float _barStartX;

	private float _pressTime;

	public bool IsFinish => _isFinish;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__KeyPress>(callBack_keyPress);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__KeyRelease>(callBack_keyRelease);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyPress>(callBack_keyPress);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyRelease>(callBack_keyRelease);
	}

	private void Update()
	{
		if (!_isFinish)
		{
			updateBarPress();
		}
	}

	public void Init(List<VecInt2> btn_list, int btn_current, int btn_press_time)
	{
		_listIndicate.Clear();
		_nowIndicateIndex = 0;
		_nowType = enumDotType.Dot;
		_BarFillTime = 1f;
		_isFinish = false;
		_bar = null;
		_barDot = null;
		_barStartX = 0f;
		_pressTime = 0f;
		if (btn_list == null)
		{
			_isFinish = true;
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < btn_list.Count; i++)
		{
			if (btn_list.get_Item(i).x == 1)
			{
				_listIndicate.Add(enumDotType.Dot);
				if (num < uiArrSprite_dot.Length)
				{
					GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(btn_list.get_Item(i).y);
					if (data != null)
					{
						uiArrSprite_dot[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(data.icon);
					}
				}
				num++;
			}
			else
			{
				if (btn_list.get_Item(i).x != 2)
				{
					continue;
				}
				_listIndicate.Add(enumDotType.Bar);
				if (num2 < uiArrSprite_barDot.Length)
				{
					GameData_Skill data2 = Singleton<DataHub>.Get().GetData<GameData_Skill>(btn_list.get_Item(i).y);
					if (data2 != null)
					{
						uiArrSprite_barDot[num2].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(data2.icon);
					}
				}
				num2++;
			}
		}
		if (_listIndicate.Count == 0)
		{
			_isFinish = true;
			return;
		}
		_nowIndicateIndex = btn_current - 1;
		_nowIndicateIndex = Mathf.Clamp(_nowIndicateIndex, 0, _listIndicate.Count - 1);
		_BarFillTime = Mathf.Max(1f, btn_press_time / 1000);
		refresh_show();
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(uiTrans_content);
		uiTrans_content.position = new Vector3(0f - bounds.center.x, transform.position.y, transform.position.z);
	}

	private void refresh_show()
	{
		int i = 0;
		int j = 0;
		int num = 0;
		for (int k = 0; k < _MAX_EACH_TYPE && k < _listIndicate.Count; k++)
		{
			if (_listIndicate.get_Item(k) == enumDotType.Dot)
			{
				int num2 = i++;
				GLMisc.SetActive(uiArrObj_dot[num2].gameObject, in_enable: true);
				uiArrObj_dot[num2].transform.localPosition = new Vector3(num, uiArrObj_dot[num2].transform.localPosition.y, uiArrObj_dot[num2].transform.localPosition.z);
				if (k == _nowIndicateIndex)
				{
					_nowType = enumDotType.Dot;
				}
				num += uiArrSprite_dot[num2].width + _INTERVAL_INDICATE;
				if (k == _nowIndicateIndex)
				{
					GLMisc.SetLocalX(uiTrans_nowNotify, uiArrObj_dot[num2].transform.localPosition.x);
				}
				continue;
			}
			int num3 = j++;
			GLMisc.SetActive(uiArrObj_barBg[num3].gameObject, in_enable: true);
			GLMisc.SetActive(uiArrObj_barDot[num3].gameObject, in_enable: true);
			uiArrObj_barBg[num3].transform.localPosition = new Vector3(num, uiArrObj_barBg[num3].transform.localPosition.y, uiArrObj_barBg[num3].transform.localPosition.z);
			uiArrSprite_bar[num3].fillAmount = 1f;
			uiArrObj_barDot[num3].transform.localPosition = new Vector3(num, uiArrObj_barDot[num3].transform.localPosition.y, uiArrObj_barDot[num3].transform.localPosition.z);
			if (k == _nowIndicateIndex)
			{
				_nowType = enumDotType.Bar;
				_bar = uiArrSprite_bar[num3];
				_barDot = uiArrObj_barDot[num3];
				_barStartX = num;
			}
			num += uiArrSprite_bar[num3].width + _INTERVAL_INDICATE;
			if (k == _nowIndicateIndex)
			{
				GLMisc.SetLocalX(uiTrans_nowNotify, uiArrObj_barDot[num3].transform.localPosition.x);
			}
		}
		for (; i < uiArrSprite_dot.Length; i++)
		{
			GLMisc.SetActive(uiArrObj_dot[i].gameObject, in_enable: false);
		}
		for (; j < uiArrObj_barBg.Length; j++)
		{
			GLMisc.SetActive(uiArrObj_barBg[j].gameObject, in_enable: false);
			GLMisc.SetActive(uiArrObj_barDot[j].gameObject, in_enable: false);
		}
	}

	private void callBack_keyPress(int in_index, int in_keyStr)
	{
		if (!_isFinish)
		{
			if (_nowType == enumDotType.Dot)
			{
				_isFinish = true;
			}
			else
			{
				_pressTime = Time.realtimeSinceStartup;
			}
		}
	}

	private void updateBarPress()
	{
		if (!_isFinish && _nowType == enumDotType.Bar)
		{
			float value = (Time.realtimeSinceStartup - _pressTime) / _BarFillTime;
			value = Mathf.Clamp01(value);
			if (_pressTime == 0f)
			{
				value = 0f;
			}
			float b = _barStartX + (float)uiArrSprite_bar[0].width - (float)uiArrSprite_barDot[0].width;
			float x = Mathf.Lerp(_barStartX, b, value);
			_barDot.transform.localPosition = new Vector3(x, _barDot.transform.localPosition.y, _barDot.transform.localPosition.z);
			GLMisc.SetLocalX(uiTrans_nowNotify, _barDot.transform.localPosition.x);
			_bar.fillAmount = 1f - value;
			if (value == 1f)
			{
				_isFinish = true;
			}
		}
	}

	private void callBack_keyRelease(int in_index, int in_keyStr)
	{
		if (!_isFinish)
		{
			_pressTime = 0f;
		}
	}
}
