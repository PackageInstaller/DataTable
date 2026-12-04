#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RTRawImageItem : AUIItemView
{
	private MonoRTRawImageItem _monoData;

	private int _uitype;

	private int _skinId;

	private string RTCamera = "RTCamera";

	private Camera _rtCamera;

	private RenderTexture _outTexture;

	private const int RTHeight = 100;

	private bool isInit;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoRTRawImageItem>();
		}
		if (_rtCamera == null)
		{
			_rtCamera = GetRTCamera();
		}
		RectTransform component = _monoData.rawimgRT.GetComponent<RectTransform>();
		_outTexture = GetRenderTexture((int)component.rect.width, (int)component.rect.height);
		_rtCamera.targetTexture = _outTexture;
		_monoData.rawimgRT.texture = _outTexture;
		isInit = true;
		RefreshRT();
	}

	protected override void OnClose()
	{
		base.OnClose();
		ClearRTCamera();
		ClearRenderTexture();
		_uitype = 0;
		_skinId = 0;
	}

	public void SetRTShow(int uiType, int skinId)
	{
		_uitype = uiType;
		_skinId = skinId;
		RefreshRT();
	}

	private void RefreshRT()
	{
		if (isInit && _skinId != 0)
		{
			if (_uitype == 0)
			{
				FormationCamera jumpRoleSkinCameraData = TbFormationCamera.Instance.GetJumpRoleSkinCameraData();
				_rtCamera.transform.localPosition = new Vector3(jumpRoleSkinCameraData.Position[0], jumpRoleSkinCameraData.Position[1] + 100f, jumpRoleSkinCameraData.Position[2]);
				RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
				RoleDetailsGoController.Instance.ChangeRoleSkin(roleSkin.RoleId, _skinId);
				RoleDetailsGoController.Instance.PlayRoleTimeline();
				UpdateRolePos();
			}
			else if (_uitype == 1)
			{
				FormationCamera jumpWeaponSkinCameraData = TbFormationCamera.Instance.GetJumpWeaponSkinCameraData();
				_rtCamera.transform.localPosition = new Vector3(jumpWeaponSkinCameraData.Position[0], jumpWeaponSkinCameraData.Position[1] + 100f, jumpWeaponSkinCameraData.Position[2]);
				WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
				RoleDetailsGoController.Instance.RefreshWeaponInfo(weaponSkin.WeaponId, _skinId, isShowEffect: true, playKillEffect: true);
				UpdateWeaponPos();
			}
		}
	}

	private void UpdateRolePos()
	{
		FormationCamera jumpRoleSkinRolePosData = TbFormationCamera.Instance.GetJumpRoleSkinRolePosData();
		RoleDetailsGoController.Instance.DoRoleGObjTransform(new Vector3(jumpRoleSkinRolePosData.Position[0], jumpRoleSkinRolePosData.Position[1] + 100f, jumpRoleSkinRolePosData.Position[2]), new Vector3(jumpRoleSkinRolePosData.Rotation[0], jumpRoleSkinRolePosData.Rotation[1], jumpRoleSkinRolePosData.Rotation[2]));
	}

	private void UpdateWeaponPos()
	{
		TableUtils.WeaponSkinsLocationType type = TableUtils.WeaponSkinsLocationType.ThirdLocation;
		WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_skinId);
		Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(type, TableUtils.WeaponSkinsLocationV3Type.Pos);
		Vector3 weaponSkinsLocation2 = data.GetWeaponSkinsLocation(type, TableUtils.WeaponSkinsLocationV3Type.Rot);
		Vector3 weaponSkinsLocation3 = data.GetWeaponSkinsLocation(type, TableUtils.WeaponSkinsLocationV3Type.Scale);
		weaponSkinsLocation.y += 100f;
		RoleDetailsGoController.Instance.DoWeaponGObjTransform(weaponSkinsLocation, weaponSkinsLocation2, weaponSkinsLocation3);
	}

	private RenderTexture GetRenderTexture(int width, int height)
	{
		return RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
	}

	private void ClearRenderTexture()
	{
		if (_outTexture != null)
		{
			RenderTexture.ReleaseTemporary(_outTexture);
			_outTexture = null;
		}
	}

	private Camera GetRTCamera()
	{
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(RTCamera);
		if (gameObject == null)
		{
			CSnapLogInstance.Error("!!! 致命异常 当前path不存在 id：" + RTCamera);
			return null;
		}
		Camera component = gameObject.GetComponent<Camera>();
		if (component == null)
		{
			CSnapLogInstance.Error("!!! 致命异常 当前go不存在LotteryItemBase ");
			return null;
		}
		return component;
	}

	private void ClearRTCamera()
	{
		if (_rtCamera != null)
		{
			AssetFacade4Lobby.DestroyGameObject(_rtCamera.gameObject);
			_rtCamera = null;
		}
	}
}
