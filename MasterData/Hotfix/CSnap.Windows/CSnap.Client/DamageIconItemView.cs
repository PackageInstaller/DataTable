using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class DamageIconItemView : AUIItemView
{
	[SerializeField]
	public RectTransform rectTrans;

	[SerializeField]
	public UIList iconList;

	public void OnRelease()
	{
		rectTrans.localPosition = Vector3.zero;
		rectTrans.localRotation = Quaternion.identity;
		rectTrans.localScale = Vector3.one;
		iconList.IdleAll();
		iconList.rectTrans.localPosition = Vector3.zero;
		iconList.rectTrans.localRotation = Quaternion.identity;
		iconList.rectTrans.localScale = Vector3.one;
		gameObject.SetActive(value: false);
	}
}
