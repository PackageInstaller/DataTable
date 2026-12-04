using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class EnemyBlipObject : AbstracBlipObject
{
	[SerializeField]
	private CanvasGroup grp_warn;

	[SerializeField]
	private Animation ani;

	[SerializeField]
	private Image icon;

	[SerializeField]
	private CanvasGroup iconCanvasGroup;

	[SerializeField]
	private CanvasGroup[] fxCanvasGroup;

	[SerializeField]
	private CanvasGroup grp_soldier;

	[SerializeField]
	private Image img_soldier;

	[SerializeField]
	private Animation ani_monster;

	[SerializeField]
	private CanvasGroup grp_monster;

	[SerializeField]
	private Image img_monster;

	[SerializeField]
	private Image img_monster2;

	[SerializeField]
	private Image img_monster3;

	[SerializeField]
	private Image img_circlePadd;

	private int curShowMonsterIcon;

	public uint EntityId;

	private const string AniClip_Name = "Ani_NmlEnemyStyleBlip_In";

	private const string AniWildMonsterHurt_Name_1 = "Ani_NmlEnemyStyleBlip_Attack_G";

	private const string AniWildMonsterHurt_Name_2 = "Ani_NmlEnemyStyleBlip_Attack_R";

	private const string AniWildMonsterEmpty_Name = "Ani_NmlEnemyStyleBlip_Normal";

	[Header("预警持续时间（注意与指示器同步）")]
	[SerializeField]
	private float WarningTime = 3f;

	private uint cur_takeDamageFrame;

	private uint cur_disappearFrame;

	protected void Awake()
	{
		UICanvasGroup = GetComponent<CanvasGroup>();
		mAlpha = UICanvasGroup.alpha;
	}

	public void Init(eMapMonsterType monsterType, uint groupId, float brithTime, int iconId = 0, int showLv = 0)
	{
		ani_monster.Play("Ani_NmlEnemyStyleBlip_Normal");
		switch (monsterType)
		{
		case eMapMonsterType.Normal:
			grp_warn.alpha = 1f;
			grp_soldier.alpha = 0f;
			grp_monster.alpha = 0f;
			Init(brithTime);
			break;
		case eMapMonsterType.WildMonster:
		{
			grp_warn.alpha = 0f;
			grp_soldier.alpha = 0f;
			grp_monster.alpha = 1f;
			if (curShowMonsterIcon == iconId)
			{
				break;
			}
			curShowMonsterIcon = iconId;
			if (UIUtils.SetImage(iconId, img_monster))
			{
				if (img_monster2 != null)
				{
					img_monster2.sprite = img_monster.sprite;
				}
				if (img_monster3 != null)
				{
					img_monster3.sprite = img_monster.sprite;
				}
			}
			bool cull = (showLv & 1) > 0;
			img_circlePadd.canvasRenderer.cull = cull;
			break;
		}
		case eMapMonsterType.ARAM_Friend:
			grp_warn.alpha = 0f;
			grp_soldier.alpha = 1f;
			grp_monster.alpha = 0f;
			img_soldier.color = UIUtils.Color_00ffd9;
			break;
		case eMapMonsterType.ARAM_Enemy:
			grp_warn.alpha = 0f;
			grp_soldier.alpha = 1f;
			grp_monster.alpha = 0f;
			img_soldier.color = UIUtils.Color_ee5555;
			break;
		case eMapMonsterType.ARAM_Neutral:
			grp_warn.alpha = 0f;
			grp_soldier.alpha = 1f;
			grp_monster.alpha = 0f;
			break;
		}
	}

	public void Init(float brithTime)
	{
		grp_warn.alpha = 1f;
		grp_soldier.alpha = 0f;
		grp_monster.alpha = 0f;
		float num = Time.time - brithTime;
		if (num < ani.get_Item("Ani_NmlEnemyStyleBlip_In").length)
		{
			float time = Mathf.Clamp(num / ani.get_Item("Ani_NmlEnemyStyleBlip_In").length, 0f, 1f);
			ani.Stop();
			ani.get_Item("Ani_NmlEnemyStyleBlip_In").time = time;
			ani.Play();
		}
		else
		{
			ResetWarnAni();
		}
	}

	private void ResetWarnAni()
	{
		iconCanvasGroup.alpha = 1f;
		CanvasGroup[] array = fxCanvasGroup;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].alpha = 0f;
		}
	}

	public override void SetVisibilityFlags(int visible)
	{
		base.SetVisibilityFlags(visible);
		if (mAlpha != (float)visible)
		{
			UICanvasGroup.alpha = visible;
			mAlpha = visible;
		}
	}

	public override void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation)
	{
		if (mCachedPosition != hudPosition)
		{
			SetPosition(hudPosition);
			mCachedPosition = hudPosition;
		}
	}

	public bool SetTakeDamageFrame(World world, uint damage, bool isTeamate)
	{
		if (cur_takeDamageFrame != damage)
		{
			cur_takeDamageFrame = damage;
			cur_disappearFrame = cur_takeDamageFrame + (uint)(WarningTime * (float)world.CommandFrameRate);
		}
		bool flag = cur_disappearFrame > world.CommandFrame;
		PlayAnimation(flag, isTeamate);
		return flag;
	}

	private void PlayAnimation(bool isPlay, bool isTeam)
	{
		if (grp_monster.alpha < 0.99f)
		{
			return;
		}
		if (isPlay)
		{
			string animation = (isTeam ? "Ani_NmlEnemyStyleBlip_Attack_G" : "Ani_NmlEnemyStyleBlip_Attack_R");
			if (!ani_monster.IsPlaying(animation))
			{
				ani_monster.Play(animation);
			}
		}
		else if (ani_monster.isPlaying)
		{
			ani_monster.Play("Ani_NmlEnemyStyleBlip_Normal");
		}
	}
}
