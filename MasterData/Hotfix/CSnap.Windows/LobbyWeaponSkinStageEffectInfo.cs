using UnityEngine;
using UnityEngine.Playables;

public struct LobbyWeaponSkinStageEffectInfo
{
	public const int KEFFECTTYPE_3D = 0;

	public const int KEFFECTTYPE_2D = 1;

	public int weaponSkinId;

	public int type;

	public GameObject gObj;

	private Animation m_anim;

	private PlayableDirector m_director;

	public Animation anim
	{
		get
		{
			if (gObj != null && m_anim == null)
			{
				m_anim = gObj.GetComponent<Animation>();
			}
			return m_anim;
		}
	}

	public PlayableDirector director
	{
		get
		{
			if (gObj != null && m_director == null)
			{
				m_director = gObj.GetComponent<PlayableDirector>();
			}
			return m_director;
		}
	}
}
