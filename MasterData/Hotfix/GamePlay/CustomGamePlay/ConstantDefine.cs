using System.Collections.Generic;

namespace CustomGamePlay;

public class ConstantDefine
{
	public const string PlayerPawnConfigFileName = "PlayerPawnPersistenceConfigComponentData";

	public const string GameModeBaseConfigTable = "GamemodebaseconfigTable";

	public const string WeaponConfigFileName = "WeapondataconfigTable";

	public const string AttributeconfigTable = "AttributeconfigTable";

	public const uint DRAW_GAME_GROUP_ID = 999u;

	public static readonly int[] InputOwnerTagArray = new int[2] { 5, 6 };

	public const int FIRE_DAMAGE_TAG = 101;

	public const int ACID_DAMAGE_TAG = 102;

	public const int ICE_DAMAGE_TAG = 103;

	public const int ELECTRIC_DAMAGE_TAG = 104;

	public const int RAY_BULLET_DAMAGE_TAG = 100;

	public static readonly List<int> RAY_BULLET_DAMAGE_TAG_LIST = new List<int> { 100 };

	public static uint[] SafeAreaPassiveGroupIDs = new uint[2] { 50006001u, 50006002u };

	public static uint[] HealPackPassiveGroupIDs = new uint[2] { 90308001u, 90308002u };
}
