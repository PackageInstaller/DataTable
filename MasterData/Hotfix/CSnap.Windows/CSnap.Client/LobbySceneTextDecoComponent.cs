using UnityEngine;

namespace CSnap.Client;

public class LobbySceneTextDecoComponent : MonoBehaviour
{
	public GameObject roleDeco;

	public GameObject roleSkinDeco;

	public GameObject weaponSkinDeco;

	private void Awake()
	{
	}

	public void SetRoleTextShow(bool showNewRole, bool showRoleSkin, bool showWeaponSkin)
	{
		SetGameObjectShow(gameObject, showNewRole | showRoleSkin | showWeaponSkin);
		SetGameObjectShow(roleDeco, showNewRole);
		SetGameObjectShow(roleSkinDeco, showRoleSkin);
		SetGameObjectShow(weaponSkinDeco, showWeaponSkin);
	}

	private void SetGameObjectShow(GameObject gameObject, bool show)
	{
		if (!(gameObject == null) && gameObject.activeSelf != show)
		{
			gameObject.SetActive(show);
		}
	}
}
