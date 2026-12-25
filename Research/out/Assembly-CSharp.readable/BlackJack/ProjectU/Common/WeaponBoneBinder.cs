using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WeaponBoneBinder : MonoBehaviour
{
	[Header("武器绑点1")]
	[SerializeField]
	protected Transform m_weapon01;

	[Header("武器绑点2")]
	[SerializeField]
	protected Transform m_weapon02;

	public Transform Weapon01
	{
		get
		{
			return m_weapon01;
		}
		set
		{
			m_weapon01 = value;
		}
	}

	public Transform Weapon02
	{
		get
		{
			return m_weapon02;
		}
		set
		{
			m_weapon02 = value;
		}
	}
}
