using System.Collections.Generic;
using UnityEngine;

public class RadarDefine
{
	public struct TransformAsset(Vector2 Size, Vector3 Rotation, Color color)
	{
		public Vector2 mSize = Size;

		public Vector3 mRotation = Rotation;

		public Color mColor = color;
	}

	public static float RADARRADIUS = 58f;

	public static float DEAD_FADE_TIME = 4f;

	public static float GHOST_FADE_TIME = 6f;

	public static float BOMB_FADE_TIME = 8f;

	public static float DEFUSER_FADE_TIME = 8f;

	public static float TIMER_INIT = -1000f;

	public static float ABOVE_BELOW_HEIGHT = 2.4f;

	public static int INVALID_INDEX = -1;

	public static float BORDER_FADE_TIME = 1f;

	public static float Br_DEAD_FADE_TIME = 20f;

	public static float Br_FALL_FADE_TIME = 10f;

	public static float Br_SAVE_FADE_TIME = 10f;

	public static string MiniMapIconPath = "Assets/UI/Atlas/Hud_Minimap/";

	public static Dictionary<PLAYER_ICON_INDICES, string> iconTypeToObj = new Dictionary<PLAYER_ICON_INDICES, string>
	{
		{
			PLAYER_ICON_INDICES.PI_FP,
			"Stats"
		},
		{
			PLAYER_ICON_INDICES.PI_CT,
			"Stats"
		},
		{
			PLAYER_ICON_INDICES.PI_T,
			"Stats"
		},
		{
			PLAYER_ICON_INDICES.PI_ENEMY,
			"Stats"
		}
	};

	public static Dictionary<PLAYER_ICON_INDICES, string> spritePath = new Dictionary<PLAYER_ICON_INDICES, string>
	{
		{
			PLAYER_ICON_INDICES.PI_FP,
			"battle_icon_location"
		},
		{
			PLAYER_ICON_INDICES.PI_CT,
			"battle_icon_location"
		},
		{
			PLAYER_ICON_INDICES.PI_T,
			"battle_icon_location"
		},
		{
			PLAYER_ICON_INDICES.PI_ENEMY,
			"battle_icon_location"
		},
		{
			PLAYER_ICON_INDICES.PI_DIRECTION_INDICATOR,
			"battle_indicator_Arrow"
		}
	};

	public static Dictionary<BLIP_ICON_INDICES, TransformAsset> MilitaryBlipBaseData = new Dictionary<BLIP_ICON_INDICES, TransformAsset>
	{
		{
			BLIP_ICON_INDICES.PI_FP,
			new TransformAsset(new Vector2(14f, 16f), Vector3.zero, new Color(1f, 1f, 1f, 0.6f))
		},
		{
			BLIP_ICON_INDICES.PI_CT,
			new TransformAsset(Vector2.one * 12f, new Vector3(0f, 0f, 45f), new Color(26f / 255f, 147f / 255f, 14f / 15f, 1f))
		},
		{
			BLIP_ICON_INDICES.PI_MONSTER,
			new TransformAsset(Vector2.one * 4f, Vector3.zero, Color.red)
		}
	};
}
