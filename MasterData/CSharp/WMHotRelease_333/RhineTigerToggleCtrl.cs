using UnityEngine;
using UnityEngine.UI;

public class RhineTigerToggleCtrl : HotBehaviour
{
	public GameObject UnSelect;

	public GameObject Select;

	public Text text;

	private int _chapterId;

	private Color _selectColor;

	private Color _unSelectColor;

	private CallbackVoid _callbackVoid;

	private bool _hasSelected;

	private void Start()
	{
	}

	public void Init(CallbackVoid callbackVoid)
	{
		_callbackVoid = callbackVoid;
		GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
		OnValueChanged(gameObject.GetComponent<Toggle>().isOn);
	}

	private void OnValueChanged(bool isOn)
	{
		ColorUtility.TryParseHtmlString("#3f3b33", out _selectColor);
		ColorUtility.TryParseHtmlString("#b9b4ae", out _unSelectColor);
		if (isOn)
		{
			if (!_hasSelected)
			{
				UnSelect.SetActive(value: false);
				Select.SetActive(value: true);
				_hasSelected = true;
				if (_callbackVoid != null)
				{
					_callbackVoid();
				}
				text.color = _selectColor;
				gameObject.transform.SetAsLastSibling();
			}
		}
		else
		{
			UnSelect.SetActive(value: true);
			Select.SetActive(value: false);
			_hasSelected = false;
			text.color = _unSelectColor;
		}
	}
}
