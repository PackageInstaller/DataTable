using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapRoleComponent : TaiWuMapComponentBase
{
	private const string Role1Name = "Role1";

	private const string Role2Name = "Role2";

	private readonly List<TaiWuUnrealSeaRoleItemController> m_roleItems = new List<TaiWuUnrealSeaRoleItemController>();

	private RectTransform m_roleRoot;

	public bool HasVisibleRole
	{
		get
		{
			for (int i = 0; i < m_roleItems.Count; i++)
			{
				if (m_roleItems.get_Item(i) != null && m_roleItems.get_Item(i).IsVisible)
				{
					return true;
				}
			}
			return false;
		}
	}

	public override void Init(TaiWuMapLayerBase _1)
	{
		base.Init(_1);
		m_roleRoot = ((_1 != null) ? _1.RolesRoot : null);
		m_roleItems.Clear();
		AddRoleItem("Role1");
		AddRoleItem("Role2");
	}

	public void UpdateRoleVisibleAndState(IList<int> _1)
	{
		for (int i = 0; i < m_roleItems.Count; i++)
		{
			TaiWuUnrealSeaRoleItemController taiWuUnrealSeaRoleItemController = m_roleItems.get_Item(i);
			if (!(taiWuUnrealSeaRoleItemController == null))
			{
				taiWuUnrealSeaRoleItemController.SetVisible(ContainsActorId(_1, taiWuUnrealSeaRoleItemController.RoleId));
			}
		}
	}

	public bool PlaceRolesToGrid(int _1, int _1, IList<int> _1, TaiWuMoveConfig _1)
	{
		if (Owner == null || Owner.RolesRoot == null)
		{
			return false;
		}
		UpdateRoleVisibleAndState(_1);
		TaiWuMapGridComponent mapComponent = Owner.GetMapComponent<TaiWuMapGridComponent>();
		if (mapComponent == null)
		{
			return false;
		}
		if (!mapComponent.TryGetGridLocalPosition(_1, _1, Owner.RolesRoot, out var _2))
		{
			HideAllRoles();
			return false;
		}
		PlaceToGrid(_2, _1);
		return true;
	}

	public void PlaceToGrid(Vector3 _1, TaiWuMoveConfig _1)
	{
		PlaceActiveRoles(_1, _1, _1: true);
	}

	public void ApplyMovePosition(Vector3 _1, TaiWuMoveConfig _1)
	{
		PlaceActiveRoles(_1, _1, _1: false);
	}

	public void PlayArriveEffectForVisibleRoles()
	{
		for (int i = 0; i < m_roleItems.Count; i++)
		{
			TaiWuUnrealSeaRoleItemController taiWuUnrealSeaRoleItemController = m_roleItems.get_Item(i);
			if (taiWuUnrealSeaRoleItemController != null && taiWuUnrealSeaRoleItemController.IsVisible)
			{
				taiWuUnrealSeaRoleItemController.PlayArriveEffect();
			}
		}
	}

	public void HideAllRoles()
	{
		for (int i = 0; i < m_roleItems.Count; i++)
		{
			if (m_roleItems.get_Item(i) != null)
			{
				m_roleItems.get_Item(i).SetVisible(_1: false);
			}
		}
	}

	public void HideRoles()
	{
		HideAllRoles();
	}

	public override void Clear()
	{
		HideAllRoles();
		m_roleItems.Clear();
		m_roleRoot = null;
	}

	private void EnsureRoleInstance(string _1, GameObject _1)
	{
		if (!string.IsNullOrEmpty(_1) && !(_1 == null) && !(m_roleRoot == null) && !(TaiWuUnrealSeaUIUtility.FindRectTransform(m_roleRoot, _1) != null))
		{
			GameObject gameObject = GameObjectUtility.CreateObject(_1, m_roleRoot);
			if (!(gameObject == null))
			{
				gameObject.name = _1;
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	private void AddRoleItem(string _1)
	{
		if (m_roleRoot == null || string.IsNullOrEmpty(_1))
		{
			return;
		}
		RectTransform rectTransform = TaiWuUnrealSeaUIUtility.FindRectTransform(m_roleRoot, _1);
		if (!(rectTransform == null))
		{
			TaiWuUnrealSeaRoleItemController taiWuUnrealSeaRoleItemController = GameObjectUtility.AddControllerToGameObject<TaiWuUnrealSeaRoleItemController>(rectTransform.gameObject);
			if (taiWuUnrealSeaRoleItemController != null && taiWuUnrealSeaRoleItemController.RoleId <= 0)
			{
				taiWuUnrealSeaRoleItemController.RoleId = ((_1 == "Role1") ? 1 : 2);
			}
			if (taiWuUnrealSeaRoleItemController != null && !m_roleItems.Contains(taiWuUnrealSeaRoleItemController))
			{
				m_roleItems.Add(taiWuUnrealSeaRoleItemController);
			}
		}
	}

	private static bool ContainsActorId(IList<int> _1, int _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) == _1)
			{
				return true;
			}
		}
		return false;
	}

	private void PlaceActiveRoles(Vector3 _1, TaiWuMoveConfig _1, bool _1)
	{
		Vector3 vector = _1;
		if (_1 && _1 != null)
		{
			vector += new Vector3(_1.roleStopOffset.x, _1.roleStopOffset.y, 0f);
		}
		int num = CountActiveRoleItems();
		if (num <= 0)
		{
			return;
		}
		Vector2 vector2 = ((_1 != null) ? _1.twoRoleOffset : Vector2.zero);
		int num2 = 0;
		for (int i = 0; i < m_roleItems.Count; i++)
		{
			TaiWuUnrealSeaRoleItemController taiWuUnrealSeaRoleItemController = m_roleItems.get_Item(i);
			if (!(taiWuUnrealSeaRoleItemController == null) && taiWuUnrealSeaRoleItemController.IsVisible)
			{
				Vector3 localPosition = vector;
				if (num == 2)
				{
					Vector2 vector3 = ((num2 == 0) ? Vector2.zero : vector2);
					localPosition += new Vector3(vector3.x, vector3.y, 0f);
				}
				taiWuUnrealSeaRoleItemController.SetLocalPosition(localPosition);
				num2++;
			}
		}
	}

	private int CountActiveRoleItems()
	{
		int num = 0;
		for (int i = 0; i < m_roleItems.Count; i++)
		{
			if (m_roleItems.get_Item(i) != null && m_roleItems.get_Item(i).IsVisible)
			{
				num++;
			}
		}
		return num;
	}
}
