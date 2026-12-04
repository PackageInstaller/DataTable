using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class TurretBlipObject : AbstracBlipObject
{
	private const string TurretNormal_AniName = "Ani_TurretStyleBlip_Minecraft_Normal";

	private const string TurretBeAttack_AniName = "Ani_TurretStyleBlip_Minecraft_Attack";

	private const string TeamateTowerBGPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Img_BattleMain_Mark_Frm3.png";

	private const string EnemyTowerBGPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Img_BattleMain_Mark_Frm2.png";

	private const string TowerBreakIconPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerBreak.png";

	private const string TowerLv1IconPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv1.png";

	private const string TowerLv2IconPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv2.png";

	private const string TowerLv3IconPath = "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv3.png";

	[SerializeField]
	private Animation ani_takeDamage;

	[SerializeField]
	private Image img_bg;

	[SerializeField]
	private Image img_turretLv;

	[SerializeField]
	private Image img_turretLv2;

	[Header("预警持续时间（注意与指示器同步）")]
	[SerializeField]
	private float WarningTime = 3f;

	private uint GroupId;

	private int cur_flags = -1;

	private uint cur_takeDamageFrame;

	private uint cur_disappearFrame;

	protected void Awake()
	{
		UICanvasGroup = GetComponent<CanvasGroup>();
	}

	public void Init(uint group, bool isTeamMate)
	{
		GroupId = group;
		Sprite sprite = null;
		sprite = ((!isTeamMate) ? AssetFacade4Battle.LoadSprite("Assets/GameRes/UI/Battle/Atlas/MiniMap/Img_BattleMain_Mark_Frm2.png") : AssetFacade4Battle.LoadSprite("Assets/GameRes/UI/Battle/Atlas/MiniMap/Img_BattleMain_Mark_Frm3.png"));
		if (sprite != null)
		{
			img_bg.sprite = sprite;
		}
	}

	public override void Clear()
	{
		base.Clear();
		PlayAnimation(isPlay: false);
	}

	public override void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation)
	{
		if (mCachedPosition != hudPosition)
		{
			SetPosition(hudPosition);
			mCachedPosition = hudPosition;
		}
	}

	public override void SetVisibilityFlags(int newFlags)
	{
		base.SetVisibilityFlags(newFlags);
		if (newFlags < 0 || cur_flags == newFlags)
		{
			return;
		}
		cur_flags = newFlags;
		string empty = string.Empty;
		Sprite sprite = AssetFacade4Battle.LoadSprite(newFlags switch
		{
			0 => "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerBreak.png", 
			1 => "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv1.png", 
			2 => "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv2.png", 
			_ => "Assets/GameRes/UI/Battle/Atlas/MiniMap/Icon_Pvpbrawl_Map_TowerLv3.png", 
		});
		if (sprite != null)
		{
			img_turretLv.sprite = sprite;
			if (img_turretLv2 != null)
			{
				img_turretLv2.sprite = sprite;
			}
		}
	}

	public bool SetTakeDamageFrame(World world, uint damage)
	{
		if (cur_takeDamageFrame != damage)
		{
			cur_takeDamageFrame = damage;
			cur_disappearFrame = cur_takeDamageFrame + (uint)(WarningTime * (float)world.CommandFrameRate);
			PlayAnimation(cur_disappearFrame > world.CommandFrame);
		}
		return cur_disappearFrame > world.CommandFrame;
	}

	private void PlayAnimation(bool isPlay)
	{
		if (isPlay)
		{
			UIUtils.SetActive(img_turretLv2.gameObject, flag: true);
			if (!ani_takeDamage.isPlaying)
			{
				ani_takeDamage.Play("Ani_TurretStyleBlip_Minecraft_Attack");
			}
		}
		else
		{
			ani_takeDamage.Stop();
			ani_takeDamage.Play("Ani_TurretStyleBlip_Minecraft_Normal");
		}
	}
}
