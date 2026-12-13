using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CharacterBoneBinder : MonoBehaviour
{
	[Header("头顶绑点（soket_Head）")]
	[SerializeField]
	protected Transform m_head;

	[Header("胸口绑点（soket_Chest）")]
	[SerializeField]
	protected Transform m_chest;

	[Header("脚底绑点（soket_Foot）")]
	[SerializeField]
	protected Transform m_foot;

	[Header("左手绑点（soket_LeftHand）")]
	[SerializeField]
	protected Transform m_leftHand;

	[Header("右手绑点（soket_RightHand）")]
	[SerializeField]
	protected Transform m_rightHand;

	[Header("特殊绑点1（soket_Special01）")]
	[SerializeField]
	protected Transform m_special01;

	[Header("特殊绑点2（soket_Special02）")]
	[SerializeField]
	protected Transform m_special02;

	[Header("特殊绑点3（soket_Special03）")]
	[SerializeField]
	protected Transform m_special03;

	[Header("特殊绑点4（soket_Special04）")]
	[SerializeField]
	protected Transform m_special04;

	private ActorBase _0024rZA;

	public Transform Head
	{
		get
		{
			return m_head;
		}
		set
		{
			m_head = value;
		}
	}

	public Transform Chest
	{
		get
		{
			return m_chest;
		}
		set
		{
			m_chest = value;
		}
	}

	public Transform Foot
	{
		get
		{
			return m_foot;
		}
		set
		{
			m_foot = value;
		}
	}

	public Transform LeftHand
	{
		get
		{
			return m_leftHand;
		}
		set
		{
			m_leftHand = value;
		}
	}

	public Transform RightHand
	{
		get
		{
			return m_rightHand;
		}
		set
		{
			m_rightHand = value;
		}
	}

	public Transform Special01
	{
		get
		{
			return m_special01;
		}
		set
		{
			m_special01 = value;
		}
	}

	public Transform Special02
	{
		get
		{
			return m_special02;
		}
		set
		{
			m_special02 = value;
		}
	}

	public Transform Special03
	{
		get
		{
			return m_special03;
		}
		set
		{
			m_special03 = value;
		}
	}

	public Transform Special04
	{
		get
		{
			return m_special04;
		}
		set
		{
			m_special04 = value;
		}
	}

	protected Transform PrimaryWeapon01
	{
		get
		{
			if (_0024rZA == null || _0024rZA.PrimaryWeaponBinder == null)
			{
				Debug.LogError("角色对象或武器Binder未初始化");
				return null;
			}
			return _0024rZA.PrimaryWeaponBinder.Weapon01;
		}
	}

	protected Transform PrimaryWeapon02
	{
		get
		{
			if (_0024rZA == null || _0024rZA.PrimaryWeaponBinder == null)
			{
				Debug.LogError("角色对象或武器Binder未初始化");
				return null;
			}
			return _0024rZA.PrimaryWeaponBinder.Weapon02;
		}
	}

	protected Transform SecondaryWeapon01
	{
		get
		{
			if (_0024rZA == null || _0024rZA.SecondaryWeaponBinder == null)
			{
				Debug.LogError("角色对象或武器Binder未初始化");
				return null;
			}
			return _0024rZA.SecondaryWeaponBinder.Weapon01;
		}
	}

	protected Transform SecondaryWeapon02
	{
		get
		{
			if (_0024rZA == null || _0024rZA.SecondaryWeaponBinder == null)
			{
				Debug.LogError("角色对象或武器Binder未初始化");
				return null;
			}
			return _0024rZA.SecondaryWeaponBinder.Weapon02;
		}
	}

	public void _0024Dub(ActorBase _1)
	{
		_0024rZA = _1;
	}

	public void _0024eub()
	{
		_0024rZA = null;
	}

	public void _0024Eub(CharacterSocketType _1, GameObject _1)
	{
		switch (_1)
		{
		case CharacterSocketType.CharacterSocketType_Head:
			_0024Fub(m_head, _1);
			break;
		case CharacterSocketType.CharacterSocketType_Chest:
			_0024Fub(m_chest, _1);
			break;
		case CharacterSocketType.CharacterSocketType_Foot:
			_0024Fub(m_foot, _1);
			break;
		case CharacterSocketType.CharacterSocketType_LeftHand:
			_0024Fub(m_leftHand, _1);
			break;
		case CharacterSocketType.CharacterSocketType_RightHand:
			_0024Fub(m_rightHand, _1);
			break;
		case CharacterSocketType.CharacterSocketType_Special01:
			_0024Fub(m_special01, _1);
			break;
		case CharacterSocketType.CharacterSocketType_Special02:
			_0024Fub(m_special02, _1);
			break;
		case CharacterSocketType.CharacterSocketType_Special03:
			_0024Fub(m_special03, _1);
			break;
		case CharacterSocketType.CharacterSocketType_Special04:
			_0024Fub(m_special04, _1);
			break;
		case CharacterSocketType.CharacterSocketType_PrimaryWeapon01:
			_0024Fub(PrimaryWeapon01, _1);
			break;
		case CharacterSocketType.CharacterSocketType_PrimaryWeapon02:
			_0024Fub(PrimaryWeapon02, _1);
			break;
		case CharacterSocketType.CharacterSocketType_SecondaryWeapon01:
			_0024Fub(SecondaryWeapon01, _1);
			break;
		case CharacterSocketType.CharacterSocketType_SecondaryWeapon02:
			_0024Fub(SecondaryWeapon02, _1);
			break;
		}
	}

	public Transform _0024fub(CharacterSocketType _1)
	{
		Transform transform = null;
		switch (_1)
		{
		case CharacterSocketType.CharacterSocketType_Head:
			transform = m_head;
			break;
		case CharacterSocketType.CharacterSocketType_Chest:
			transform = m_chest;
			break;
		case CharacterSocketType.CharacterSocketType_Foot:
			transform = m_foot;
			break;
		case CharacterSocketType.CharacterSocketType_LeftHand:
			transform = m_leftHand;
			break;
		case CharacterSocketType.CharacterSocketType_RightHand:
			transform = m_rightHand;
			break;
		case CharacterSocketType.CharacterSocketType_Special01:
			transform = m_special01;
			break;
		case CharacterSocketType.CharacterSocketType_Special02:
			transform = m_special02;
			break;
		case CharacterSocketType.CharacterSocketType_Special03:
			transform = m_special03;
			break;
		case CharacterSocketType.CharacterSocketType_Special04:
			transform = m_special04;
			break;
		case CharacterSocketType.CharacterSocketType_PrimaryWeapon01:
			transform = PrimaryWeapon01;
			break;
		case CharacterSocketType.CharacterSocketType_PrimaryWeapon02:
			transform = PrimaryWeapon02;
			break;
		case CharacterSocketType.CharacterSocketType_SecondaryWeapon01:
			transform = SecondaryWeapon01;
			break;
		case CharacterSocketType.CharacterSocketType_SecondaryWeapon02:
			transform = SecondaryWeapon02;
			break;
		case CharacterSocketType.CharacterSocketType_HudRoot:
			if (_0024rZA != null)
			{
				transform = _0024rZA.HudRoot;
			}
			break;
		default:
			transform = base.transform;
			break;
		}
		if (transform == null)
		{
			transform = base.transform;
		}
		return transform;
	}

	private void _0024Fub(Transform _1, GameObject _1)
	{
		if (_1 != null)
		{
			_1.transform.SetParent(_1, worldPositionStays: false);
			_1.transform.localPosition = Vector3.zero;
			_1.transform.localRotation = Quaternion.identity;
			_1.transform.localScale = Vector3.one;
		}
		else
		{
			UnityEngine.Debug.LogError("绑定点不存在!");
		}
	}

	public void _0024gub(string _1)
	{
	}

	public void _0024Gub(int _1)
	{
	}

	public void _0024hub(int _1)
	{
	}

	public void _0024Hub(AnimationEvent _1)
	{
	}

	public void _0024iub(AnimationEvent _1)
	{
	}
}
