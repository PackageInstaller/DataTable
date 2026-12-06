using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_enemyPointer : UIComponentBase
{
	public UIWidget uiWidget;

	public GameObject uiSprite_arrow;

	public Transform uiTrans_head;

	private VecInt2 screenSize;

	public override void Reset()
	{
		if (MonoSingleton<RenderMgr>.Valid())
		{
			int widthMainRT = MonoSingleton<RenderMgr>.Get().WidthMainRT;
			int heightMainRT = MonoSingleton<RenderMgr>.Get().HeightMainRT;
			if ((float)widthMainRT / (float)heightMainRT > GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y)
			{
				float num = GUIRoot.BASE_PIXEL_Y / (float)Screen.height;
				screenSize = new VecInt2((int)(GUIRoot.BASE_PIXEL_X / num), heightMainRT);
			}
			else
			{
				screenSize = new VecInt2(widthMainRT, heightMainRT);
			}
		}
	}

	public void SetPointTo(Vector3 in_footWorldPos, Vector3 in_headWorldPos)
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera == null)
		{
			return;
		}
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (uICamera == null || !MonoSingleton<WorldTargetInput>.Valid())
		{
			return;
		}
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target == null)
		{
			return;
		}
		Vector3 in_worldPos = (in_footWorldPos + in_headWorldPos) / 2f;
		Vector3 screenPositionFromWorldPosition = GLMisc.GetScreenPositionFromWorldPosition(mainCamera, in_footWorldPos);
		Vector3 screenPositionFromWorldPosition2 = GLMisc.GetScreenPositionFromWorldPosition(mainCamera, in_headWorldPos);
		Vector3 screenPositionFromWorldPosition3 = GLMisc.GetScreenPositionFromWorldPosition(mainCamera, in_worldPos);
		Vector2 in_rectCorner = new Vector2((float)(Screen.width - screenSize.x) * 0.5f, 0f);
		Vector2 in_rectCorner2 = new Vector2((float)(Screen.width + screenSize.x) * 0.5f, screenSize.y);
		bool flag = GLMisc.IsPointInRect(screenPositionFromWorldPosition, in_rectCorner, in_rectCorner2);
		bool flag2 = GLMisc.IsPointInRect(screenPositionFromWorldPosition2, in_rectCorner, in_rectCorner2);
		if (flag || flag2)
		{
			if (uiWidget.alpha != 0f)
			{
				uiWidget.alpha = 0f;
			}
			return;
		}
		if (uiWidget.alpha != 1f)
		{
			uiWidget.alpha = 1f;
		}
		Vector3 vector = mainCamera.WorldToScreenPoint(target.Position);
		List<Vector2> list = new List<Vector2>();
		if ((float)Screen.width / (float)Screen.height > GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y)
		{
			float num = GUIRoot.BASE_PIXEL_Y / (float)Screen.height;
			GLMisc.LineSegementRectIntersect(in_rectCorner1: new Vector2(((float)Screen.width - GUIRoot.BASE_PIXEL_X / num) * 0.5f, 0f), in_rectCorner2: new Vector2(((float)Screen.width + GUIRoot.BASE_PIXEL_X / num) * 0.5f, Screen.height), in_p1: vector, in_p2: screenPositionFromWorldPosition3, ot_intersection: list);
		}
		else
		{
			GLMisc.LineSegementRectIntersect(vector, screenPositionFromWorldPosition3, new Vector2(0f, 0f), new Vector2(Screen.width, Screen.height), list);
		}
		if (list.Count == 0)
		{
			if (uiWidget.alpha != 0f)
			{
				uiWidget.alpha = 0f;
			}
			return;
		}
		Vector2 vector2 = uICamera.ScreenToWorldPoint(list.get_Item(0));
		transform.position = new Vector3(vector2.x, vector2.y, transform.position.z);
		Vector2 vector3 = new Vector2(0f, 1f);
		Vector2 vector4 = screenPositionFromWorldPosition3 - vector;
		vector4.Normalize();
		float num2 = Vector2.Angle(vector3, vector4);
		if (Vector3.Cross(vector3, vector4).z > 0f)
		{
			num2 = 360f - num2;
		}
		num2 = -1f * num2;
		Vector3 euler = new Vector3(0f, 0f, num2);
		uiSprite_arrow.transform.localRotation = Quaternion.Euler(euler);
		Vector2 vector5 = -90f * vector4;
		uiTrans_head.localPosition = new Vector3(vector5.x, vector5.y, uiTrans_head.localPosition.z);
	}
}
