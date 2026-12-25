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

	public override void Init(TaiWuMapLayerBase p1)
	{
		base.Init(p1);
		m_roleRoot = ((p1 != null) ? p1.RolesRoot : null);
		m_roleItems.Clear();
		AddRoleItem("Role1");
		AddRoleItem("Role2");
	}

	public void UpdateRoleVisibleAndState(IList<int> p1)
	{
		for (int i = 0; i < m_roleItems.Count; i++)
		{
			TaiWuUnrealSeaRoleItemController taiWuUnrealSeaRoleItemController = m_roleItems.get_Item(i);
			if (!(taiWuUnrealSeaRoleItemController == null))
			{
				taiWuUnrealSeaRoleItemController.SetVisible(ContainsActorId(p1, taiWuUnrealSeaRoleItemController.RoleId));
			}
		}
	}

	public bool PlaceRolesToGrid(int p1, int p2, IList<int> p3, TaiWuMoveConfig p4)
	{
		if (Owner == null || Owner.RolesRoot == null)
		{
			return false;
		}
		UpdateRoleVisibleAndState(p3);
		TaiWuMapGridComponent mapComponent = Owner.GetMapComponent<TaiWuMapGridComponent>();
		if (mapComponent == null)
		{
			return false;
		}
		if (!mapComponent.TryGetGridLocalPosition(p1, p2, Owner.RolesRoot, out var p5))
		{
			HideAllRoles();
			return false;
		}
		PlaceToGrid(p5, p4);
		return true;
	}

	public void PlaceToGrid(Vector3 p1, TaiWuMoveConfig p2)
	{
		PlaceActiveRoles(p1, p2, p3: true);
	}

	public void ApplyMovePosition(Vector3 p1, TaiWuMoveConfig p2)
	{
		PlaceActiveRoles(p1, p2, p3: false);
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
				m_roleItems.get_Item(i).SetVisible(p1: false);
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

	private void EnsureRoleInstance(string p1, GameObject p2)
	{
		if (!string.IsNullOrEmpty(p1) && !(p2 == null) && !(m_roleRoot == null) && !(TaiWuUnrealSeaUIUtility.FindRectTransform(m_roleRoot, p1) != null))
		{
			GameObject gameObject = GameObjectUtility.CreateObject(p2, m_roleRoot);
			if (!(gameObject == null))
			{
				gameObject.name = p1;
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	private void AddRoleItem(string p1)
	{
		if (m_roleRoot == null || string.IsNullOrEmpty(p1))
		{
			return;
		}
		RectTransform rectTransform = TaiWuUnrealSeaUIUtility.FindRectTransform(m_roleRoot, p1);
		if (!(rectTransform == null))
		{
			TaiWuUnrealSeaRoleItemController taiWuUnrealSeaRoleItemController = GameObjectUtility.AddControllerToGameObject<TaiWuUnrealSeaRoleItemController>(rectTransform.gameObject);
			if (taiWuUnrealSeaRoleItemController != null && taiWuUnrealSeaRoleItemController.RoleId <= 0)
			{
				taiWuUnrealSeaRoleItemController.RoleId = ((p1 == "Role1") ? 1 : 2);
			}
			if (taiWuUnrealSeaRoleItemController != null && !m_roleItems.Contains(taiWuUnrealSeaRoleItemController))
			{
				m_roleItems.Add(taiWuUnrealSeaRoleItemController);
			}
		}
	}

	private static bool ContainsActorId(IList<int> p1, int p2)
	{
		if (p1 == null || p2 <= 0)
		{
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) == p2)
			{
				return true;
			}
		}
		return false;
	}

	private void PlaceActiveRoles(Vector3 p1, TaiWuMoveConfig p2, bool p3)
	{
		Vector3 vector = p1;
		if (p3 && p2 != null)
		{
			vector += new Vector3(p2.roleStopOffset.x, p2.roleStopOffset.y, 0f);
		}
		int num = CountActiveRoleItems();
		if (num <= 0)
		{
			return;
		}
		Vector2 vector2 = ((p2 != null) ? p2.twoRoleOffset : Vector2.zero);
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
