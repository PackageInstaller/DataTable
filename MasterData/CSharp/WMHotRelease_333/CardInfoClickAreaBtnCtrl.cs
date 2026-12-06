using UnityEngine;
using UnityEngine.UI;

public class CardInfoClickAreaBtnCtrl : HotBehaviour
{
	public GameObject ShowImg;

	public Text NameText;

	private CallbackVoid _callbackVoid;

	private string _name;

	public void Init(CallbackVoid callbackVoid, string name)
	{
		_name = name;
		_callbackVoid = callbackVoid;
		transform.GetComponent<Toggle>().onValueChanged.AddListener(OnClickToggle);
		NameText.text = $"<color=#e8e4dd>{name}</color>";
	}

	public void OnClickToggle(bool isOn)
	{
		if (isOn)
		{
			ShowImg.SetActive(value: true);
			if (_callbackVoid != null)
			{
				_callbackVoid();
			}
			NameText.text = $"<color=#373632>{_name}</color>";
		}
		else
		{
			NameText.text = $"<color=#e8e4dd>{_name}</color>";
			ShowImg.SetActive(value: false);
		}
	}
}
