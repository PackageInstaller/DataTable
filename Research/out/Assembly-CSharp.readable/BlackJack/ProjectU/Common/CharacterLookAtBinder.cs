using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CharacterLookAtBinder : MonoBehaviour
{
	[Header("主绑点")]
	[SerializeField]
	protected Transform m_mainLookAtBinder;

	[Header("其他绑点")]
	[SerializeField]
	protected Transform[] m_otherLookAtBinders;

	public Transform MainLookAtBinder
	{
		get
		{
			return m_mainLookAtBinder;
		}
		set
		{
			m_mainLookAtBinder = value;
		}
	}

	public Transform[] OtherLookAtBinders
	{
		get
		{
			return m_otherLookAtBinders;
		}
		set
		{
			m_otherLookAtBinders = value;
		}
	}
}
