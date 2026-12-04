using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class InteractSelectItemInfo : MonoBehaviour
{
	public Transform ItemIconTrans;

	public Transform InteractIconTrans;

	public Image ItemIconImage;

	public Image InteractIconImage;

	public UITextMeshPro ItemNameText;

	public Button SelectBtn;

	private IBattleMainSelectItem mProxy;

	private BattleMainSelectItemDel mSelectItemCallBack;

	public bool Init(int _itemId, IBattleMainSelectItem _selectItem, BattleMainSelectItemDel _selectItemCallBack)
	{
		if (!_selectItem.OnInit(_itemId))
		{
			return false;
		}
		mProxy = _selectItem;
		mSelectItemCallBack = _selectItemCallBack;
		ItemNameText.SetText(mProxy.GetItemNameId(), mProxy.GetId());
		Sprite itemIcon = mProxy.GetItemIcon();
		if (null == itemIcon)
		{
			UIUtils.SetActive(ItemIconImage.gameObject, flag: false);
		}
		else
		{
			UIUtils.SetActive(ItemIconImage.gameObject, flag: true);
			ItemIconImage.sprite = mProxy.GetItemIcon();
		}
		SelectBtn.onClick.AddListener(OnClick);
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			component.enabled = false;
		}
		gameObject.SetActive(value: true);
		return true;
	}

	public IBattleMainSelectItem GetProxy()
	{
		return mProxy;
	}

	public int GetId()
	{
		return mProxy.GetId();
	}

	private void OnClick()
	{
		mSelectItemCallBack(GetId(), 1);
	}

	public void Clear()
	{
		mSelectItemCallBack = null;
		SelectBtn.onClick.RemoveListener(OnClick);
		gameObject.SetActive(value: false);
		mProxy = null;
	}
}
