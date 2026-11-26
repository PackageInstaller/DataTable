using System.Collections.Generic;
using Azur.Gameplay.World.Object;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPropertyDefine
{
	public static readonly Dictionary<string, EPropertyValueType> propertyDict = new Dictionary<string, EPropertyValueType>
	{
		{
			"hateValue",
			EPropertyValueType.Int
		},
		{
			"walkAnim",
			EPropertyValueType.String
		},
		{
			"runAnim",
			EPropertyValueType.String
		},
		{
			"baseWalkSpeed",
			EPropertyValueType.Float
		},
		{
			"baseRunSpeed",
			EPropertyValueType.Float
		},
		{
			"hatredRadius",
			EPropertyValueType.Float
		},
		{
			"patrolRadius",
			EPropertyValueType.Float
		},
		{
			"patrolHeight",
			EPropertyValueType.Float
		},
		{
			"patrolSpeed",
			EPropertyValueType.Float
		},
		{
			"patrolInterval",
			EPropertyValueType.Float
		},
		{
			"patrolMotion",
			EPropertyValueType.Int
		},
		{
			"chaseRadius",
			EPropertyValueType.Float
		},
		{
			"chaseHeight",
			EPropertyValueType.Float
		},
		{
			"escapeRadius",
			EPropertyValueType.Float
		},
		{
			"escapeInnerRadius",
			EPropertyValueType.Float
		},
		{
			"strongAlertRadius",
			EPropertyValueType.Float
		},
		{
			"strongAlertHeight",
			EPropertyValueType.Float
		},
		{
			"strongAlertAngle",
			EPropertyValueType.Float
		},
		{
			"weakAlertRadius",
			EPropertyValueType.Float
		},
		{
			"weakAlertHeight",
			EPropertyValueType.Float
		},
		{
			"weakAlertAngle",
			EPropertyValueType.Float
		},
		{
			"strongAlertValueEdge",
			EPropertyValueType.Float
		},
		{
			"weakAlertValueEdge",
			EPropertyValueType.Float
		},
		{
			"alertValueKeepTime",
			EPropertyValueType.Float
		},
		{
			"alertValueCoolTime",
			EPropertyValueType.Float
		},
		{
			"weakAlertValueAdd",
			EPropertyValueType.Float
		},
		{
			"strongAlertValueAdd",
			EPropertyValueType.Float
		},
		{
			"backStartAlertValueDel",
			EPropertyValueType.Float
		},
		{
			"commonAlertValueDel",
			EPropertyValueType.Float
		}
	};

	public const string hateValue = "hateValue";

	public const string walkAnim = "walkAnim";

	public const string runAnim = "runAnim";

	public const string baseWalkSpeed = "baseWalkSpeed";

	public const string baseRunSpeed = "baseRunSpeed";

	public const string hatredRadius = "hatredRadius";

	public const string patrolRadius = "patrolRadius";

	public const string patrolHeight = "patrolHeight";

	public const string patrolSpeed = "patrolSpeed";

	public const string patrolInterval = "patrolInterval";

	public const string patrolMotion = "patrolMotion";

	public const string chaseRadius = "chaseRadius";

	public const string chaseHeight = "chaseHeight";

	public const string escapeRadius = "escapeRadius";

	public const string escapeInnerRadius = "escapeInnerRadius";

	public const string strongAlertRadius = "strongAlertRadius";

	public const string strongAlertHeight = "strongAlertHeight";

	public const string strongAlertAngle = "strongAlertAngle";

	public const string weakAlertRadius = "weakAlertRadius";

	public const string weakAlertHeight = "weakAlertHeight";

	public const string weakAlertAngle = "weakAlertAngle";

	public const string strongAlertValueEdge = "strongAlertValueEdge";

	public const string weakAlertValueEdge = "weakAlertValueEdge";

	public const string alertValueKeepTime = "alertValueKeepTime";

	public const string alertValueCoolTime = "alertValueCoolTime";

	public const string weakAlertValueAdd = "weakAlertValueAdd";

	public const string strongAlertValueAdd = "strongAlertValueAdd";

	public const string backStartAlertValueDel = "backStartAlertValueDel";

	public const string commonAlertValueDel = "commonAlertValueDel";

	public const string leaveBattleTime = "leaveBattleTime";

	public const string traceFailureRadius = "traceFailureRadius";

	public const string visionDistance = "visionDistance";

	public const string warningDistance = "warningDistance";

	public const string alertStateType = "alertStateType";

	public const string characterState = "characterState";
}
