using UnityEngine;

public class WeaponSkinCollider : MonoBehaviour
{
	public string[] HideWeaponComponents;

	public Vector3 localPositionSkinColliderNode = new Vector3(-0.1161969f, -0.06981468f, 0f);

	public int Index = 1;

	private Transform EHIKFPIJAIP()
	{
		if (base.transform.parent.name == "SkinColliderNode")
		{
			return base.transform.parent;
		}
		WeaponSkinHideObj componentInParent = base.transform.parent.GetComponentInParent<WeaponSkinHideObj>();
		if (componentInParent != null)
		{
			Transform transform = componentInParent.transform.parent.Find("Weapon/SkinColliderNode");
			if (transform != null)
			{
				return transform;
			}
			Transform transform2 = componentInParent.transform.parent.Find("Weapon");
			if (transform2 != null)
			{
				GameObject gameObject = new GameObject("SkinColliderNode");
				gameObject.transform.parent = transform2;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = localPositionSkinColliderNode;
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				return gameObject.transform;
			}
		}
		return null;
	}

	public void PIINFHBHEOD()
	{
		Transform transform = EHIKFPIJAIP();
		if (transform != null)
		{
			gameObject.transform.parent = transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		}
	}
}
