using UnityEngine;
using UnityEngine.UI;

public class GetDrawCardPoolTabCtrl : HotBehaviour
{
	public Text Title;

	public GameObject Select;

	public GameObject UnSelect;

	private CallBackobject _callback;

	private string _name;

	private CardPool _cardPool;

	private bool _hasSelected;

	public static GetDrawCardPoolTabCtrl Show(Transform parent, string name, CardPool cardPool, CallBackobject callback, ToggleGroup group = null)
	{
		GetDrawCardPoolTabCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/GetDrawCardPoolTab", -1, string.Empty).GetHotComponent<GetDrawCardPoolTabCtrl>();
		hotComponent.Init(name, cardPool, callback, group);
		return hotComponent;
	}

	private void Init(string name, CardPool cardPool, CallBackobject callback, ToggleGroup group = null)
	{
		_name = name;
		_callback = callback;
		_cardPool = cardPool;
		if (group != null)
		{
			GetComponent<Toggle>().group = group;
		}
		GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
		OnValueChanged(gameObject.GetComponent<Toggle>().isOn);
	}

	private void OnValueChanged(bool isOn)
	{
		if (isOn)
		{
			if (!_hasSelected)
			{
				Select.SetActive(value: true);
				UnSelect.SetActive(value: false);
				_hasSelected = true;
				Title.text = "<color=#fffee3> " + _name + " </color>";
				if (_callback != null)
				{
					_callback((int)_cardPool);
				}
			}
		}
		else
		{
			Select.SetActive(value: false);
			UnSelect.SetActive(value: true);
			_hasSelected = false;
			Title.text = "<color=#504e4a> " + _name + " </color>";
		}
	}
}
