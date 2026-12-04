using Model;
using UnityEngine;

namespace CSnap.Client;

public class BattleSettleSceneComponent : MonoBehaviour
{
	private const string Stage1_AniName = "Ani_BattleResultBg_2_In";

	private const string Stage2_AniName = "Ani_BattleResultBg_2_In_2";

	private const string Stage3_AniName = "Ani_BattleResultBg_2_In_3";

	private const string Stage4_AniName = "Ani_BattleResultBg_2_In_4";

	[SerializeField]
	private Animation _VFX;

	[SerializeField]
	private Transform _Root;

	[SerializeField]
	private SpriteRenderer _RoleImg1;

	[SerializeField]
	private SpriteRenderer _RoleImg2;

	public bool isPlaying => _VFX.isPlaying;

	public float Distance => _Root.localPosition.z;

	private void Awake()
	{
		ModelFacade4All.GetModel<ModelBattleSettle>().SetCameraScenePrefab(this);
	}

	private void OnDestroy()
	{
		ModelFacade4All.GetModel<ModelBattleSettle>().SetCameraScenePrefab(null);
	}

	public void SetForceRenderingOff(bool isOff)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].forceRenderingOff = isOff;
		}
	}

	public AnimationClip GetAnimationClip(int stage)
	{
		if (_VFX == null)
		{
			return null;
		}
		string text = string.Empty;
		switch (stage)
		{
		case 0:
			text = "Ani_BattleResultBg_2_In";
			break;
		case 1:
			text = "Ani_BattleResultBg_2_In_2";
			break;
		case 2:
			text = "Ani_BattleResultBg_2_In_3";
			break;
		case 3:
			text = "Ani_BattleResultBg_2_In_4";
			break;
		}
		return _VFX.get_Item(text).clip;
	}

	public void PlayAnimation(int stage)
	{
		if (!(_VFX == null))
		{
			string text = string.Empty;
			switch (stage)
			{
			case 0:
				text = "Ani_BattleResultBg_2_In";
				break;
			case 1:
				text = "Ani_BattleResultBg_2_In_2";
				break;
			case 2:
				text = "Ani_BattleResultBg_2_In_3";
				break;
			case 3:
				text = "Ani_BattleResultBg_2_In_4";
				break;
			}
			if (_VFX.isPlaying)
			{
				_VFX.Stop();
			}
			if (!string.IsNullOrEmpty(text))
			{
				_VFX.Play(text);
			}
		}
	}

	public void SetMvpRoleImg(int iconId)
	{
		UIUtils.SetImageAsync(iconId, _RoleImg1);
	}

	public void SetOwnerRoleImg(int iconId)
	{
		UIUtils.SetImageAsync(iconId, _RoleImg2);
	}
}
