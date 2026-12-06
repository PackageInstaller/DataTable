using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class RoleEditGridItem
{
	private Button _btn;

	private Color _selectColor;

	private CallBackVoid _onSelect;

	private bool _isSelected;

	public GameObject gameObject
	{
		[CompilerGenerated]
		get
		{
			return _btn.gameObject;
		}
	}

	public bool isSelfPos { get; private set; }

	public GridVector pos { get; private set; }

	public bool isSelected
	{
		[CompilerGenerated]
		get
		{
			return _isSelected;
		}
	}

	public static RoleEditGridItem Create(Transform parent, GridVector pos, bool isSelfPos, Color selectColor, CallBackVoid onSelect)
	{
		GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>("UIPrefabsScenes/BattleEditScene/RoleEditScene/RoleEditGridItem"));
		gameObject.transform.parent = parent;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
		RoleEditGridItem roleEditGridItem = new RoleEditGridItem();
		roleEditGridItem.Init(gameObject, pos, isSelfPos, selectColor, onSelect);
		return roleEditGridItem;
	}

	private void Init(GameObject gameObject, GridVector pos, bool isSelfPos, Color selectColor, CallBackVoid onSelect)
	{
		_btn = gameObject.GetComponent<Button>();
		this.pos = pos;
		this.isSelfPos = isSelfPos;
		_selectColor = selectColor;
		_onSelect = onSelect;
		_btn.onClick.AddListener(OnClickItem);
		if (isSelfPos)
		{
			_btn.image.color = Color.yellow;
		}
	}

	public void OnClickItem()
	{
		if (!isSelfPos)
		{
			_isSelected = !_isSelected;
			OnSelect();
			if (_onSelect != null)
			{
				_onSelect();
			}
		}
	}

	public void Select(bool isSelect)
	{
		if (!isSelfPos)
		{
			_isSelected = isSelect;
			OnSelect();
		}
	}

	private void OnSelect()
	{
		_btn.image.color = ((!_isSelected) ? Color.white : _selectColor);
	}
}
