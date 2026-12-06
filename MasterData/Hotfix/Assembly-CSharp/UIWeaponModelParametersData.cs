using System;
using UnityEngine;

[Serializable]
public class UIWeaponModelParametersData
{
	[Serializable]
	public class AccessoryViewTrans
	{
		public float focusDistance = 0.8f;

		public Vector3 euler = new Vector3(0f, 0f, 0f);

		public Vector3 position = new Vector3(0f, 0f, 0f);
	}

	[Header("Model View")]
	public float modelViewRange = 2f;

	public float modelViewOffsetY = 0.05f;

	public Vector3 modelPosition = new Vector3(0f, 0f, 0f);

	public Vector3 modelEuler = new Vector3(0f, 180f, 0f);

	[Header("Accessory View")]
	public Vector3 accessoryViewEuler = new Vector3(2f, 140f, -20f);

	public Vector3 accessoryViewPosition = new Vector3(0f, 0f, 0f);

	public AccessoryViewTrans[] accessoryViewTrans = new AccessoryViewTrans[0];

	[Header("ES Weapon View PC")]
	public Vector3 esModelPosition = new Vector3(0.5f, 0f, 0f);

	[Header("ES Weapon View Mobile")]
	public Vector3 esModelPositionMobile = new Vector3(0.5f, 0f, 0f);

	[Header("ES Handbook Gun View PC")]
	public Vector3 esHandbookGunModelPosition = Vector3.zero;

	[Header("ES Handbook Gun View Mobile")]
	public Vector3 esHandbookGunModelPositionMobile = Vector3.zero;

	[Header("ES Weapon Skin View PC")]
	public Vector3 esWeaponSkinModelPosition = Vector3.zero;

	[Header("ES Weapon Skin View Mobile")]
	public Vector3 esWeaponSkinModelPositionMobile = Vector3.zero;

	[Header("ES Weapon Show View PC")]
	public Vector3 esWeaponShowModelPosition = Vector3.zero;

	[Header("ES Weapon Show View Mobile")]
	public Vector3 esWeaponShowModelPositionMobile = Vector3.zero;

	public Vector3 CDPGHHKIIEG()
	{
		if (!PKKALOIOBAO())
		{
			return esWeaponSkinModelPositionMobile;
		}
		return esWeaponSkinModelPosition;
	}

	public static bool PKKALOIOBAO()
	{
		if (GameRoot.Instance == null)
		{
			return true;
		}
		return GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
	}

	public Vector3 PJNLENMBHDC()
	{
		if (!PKKALOIOBAO())
		{
			return esWeaponShowModelPositionMobile;
		}
		return esWeaponShowModelPosition;
	}

	public Vector3 NLHOJGDOIAK()
	{
		if (!PKKALOIOBAO())
		{
			return esHandbookGunModelPositionMobile;
		}
		return esHandbookGunModelPosition;
	}

	public Vector3 OFOJMBCCGJA()
	{
		if (!PKKALOIOBAO())
		{
			return esModelPositionMobile;
		}
		return esModelPosition;
	}
}
