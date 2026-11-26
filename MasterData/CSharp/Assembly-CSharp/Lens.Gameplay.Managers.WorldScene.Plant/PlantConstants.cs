using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public static class PlantConstants
{
	public const int DATA_VERSION = 2;

	public const int MOBILE_SCALE_VERSION = 2;

	public const int MAX_LOD = 4;

	public static int LOADED_VERSION = 0;

	public static int CELL_SIZE = 128;

	public static int CULLING_SIZE = 64;

	public static int LOAD_RANGE = 2;

	public static int CULLING_RANGE = 2;

	public static int REMOVE_COUNT = 2;

	public static int CELL_Size_PC = 128;

	public static int CULLING_SIZE_PC = 64;

	public static int CELL_Size_Mobile = 64;

	public static int CULLING_SIZE_Mobile = 32;

	public static int BAKED_SIZE = 8;

	public const int TILE_MAX_CACHE = 10;

	public static int TILE_PER_FRAME = 2;

	public static int TILE_PER_FRAME_PC = 2;

	public static int TILE_PER_FRAME_MOBILE = 1;

	public static bool DEBUG = false;

	public static float SPHERE_SCALE = 0.25f;

	public static float drawDistance = 128f;

	public static float positionThreshold = 60f;

	public static float rotationThreshold = 960f;

	public static string EXPORT_PATH = "Assets/ResourcesAssets/Scene/";

	public static bool USE_SIMPLE = false;

	public static int STRIDE = 16;

	public const float CUT_GRASS_BUCKET_MIN_SIZE = 0.5f;

	public const int CUT_GRASS_BUCKET_TARGET_COUNT = 4;

	public static bool USE_OVERRIDE = false;

	public static Material OVERRIDE_MAT = null;

	public const string BINARY_UNIT_TAG = "PlantBinaryUnit";

	public const string BINARY_HEAD_TAG = "PlantBinaryHead";

	public const string RT_TAG = "PlantRuntimeData";

	public static bool SKIP_READER_WARMUP => USE_SIMPLE;

	public static bool Enable { get; set; } = true;

	public static bool Block { get; set; } = false;

	public static void SetUseSimple(bool b)
	{
		USE_SIMPLE = b;
		STRIDE = (b ? 5 : 16);
	}

	public static void Getplatform(string platformname)
	{
		if (platformname == "Standalone")
		{
			CELL_SIZE = CELL_Size_PC;
			CULLING_SIZE = CULLING_SIZE_PC;
			TILE_PER_FRAME = TILE_PER_FRAME_PC;
		}
		else if (platformname == "Mobile")
		{
			CELL_SIZE = CELL_Size_Mobile;
			CULLING_SIZE = CULLING_SIZE_Mobile;
			TILE_PER_FRAME = TILE_PER_FRAME_MOBILE;
		}
		else
		{
			MJLog.LogError("Unknown platform: {0}", platformname, ELogModule.World);
		}
	}
}
