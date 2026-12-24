namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放飞行特效", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/特效")]
	[Game.Base.UniScript.CanvasCore.Design.Description("在自身与敌方前台之间播放飞行特效，可配置挂点和局部偏移，不等待飞行结束。（已废弃，请改用转移Token节点的飞行特效配置）", "")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete("请改用转移Token节点的飞行特效配置")]
	public class TS_PlayFlyEffect : ATargetScriptBase, IResourceMapping, IMemoryPackable<TS_PlayFlyEffect>, IMemoryPackFormatterRegister
	{
		[ViewScript]
		public enum EFlyDirection
		{
			SelfToEnemy,
			EnemyToSelf
		}

		[MemoryPack.Internal.Preserve]
		private sealed class TS_PlayFlyEffectFormatter : MemoryPackFormatter<TS_PlayFlyEffect>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_PlayFlyEffect value)
			{
				TS_PlayFlyEffect.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_PlayFlyEffect value)
			{
				TS_PlayFlyEffect.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("方向", 0)]
		[HideInInspector]
		[Tooltip("自身 = Owner(默认 Buff 持有者)；敌方 = 对方队伍当前前台角色")]
		[fsSerializeAs("dir")]
		[MemoryPackOrder(0)]
		public EFlyDirection direction;

		[HideInInspector]
		[ResourceMapping(EResourceMappingType.Effect, 0)]
		[fsSerializeAs("res")]
		[MemoryPackOrder(1)]
		public string res;

		[Game.Base.UniScript.CanvasCore.Design.Name("数量", 0)]
		[Tooltip("同时飞出的条数，每条各走一条弧线，最少 1")]
		[fsSerializeAs("cnt")]
		[MemoryPackOrder(2)]
		public int count = 1;

		[Game.Base.UniScript.CanvasCore.Design.Name("速度(米/秒)", 0)]
		[Tooltip("飞行速度，单位 米/秒")]
		[fsSerializeAs("spd")]
		[MemoryPackOrder(3)]
		public float speed = 1270270880;

		[Game.Base.UniScript.CanvasCore.Design.Name("侧向弯曲(米)", 0)]
		[Tooltip("弧线向侧面鼓出的最大距离，正值偏向“起点看向终点”的右侧，负值偏左，0 为不侧弯")]
		[fsSerializeAs("lat")]
		[MemoryPackOrder(4)]
		public float arcOffset = -2146324607;

		[Game.Base.UniScript.CanvasCore.Design.Name("高度弯曲(米)", 0)]
		[Tooltip("弧线向上拱起的最大高度，0 为不拱起")]
		[fsSerializeAs("hgt")]
		[MemoryPackOrder(5)]
		public float arcHeight = -1327110102;

		[Game.Base.UniScript.CanvasCore.Design.Name("随机程度", 0)]
		[Tooltip("多条时弧线的打散程度：0 为规则交替排开，1 为侧向和高度完全随机")]
		[fsSerializeAs("rnd")]
		[MemoryPackOrder(6)]
		public float arcRandom;

		[Game.Base.UniScript.CanvasCore.Design.Name("朝向飞行方向", 0)]
		[Tooltip("勾选后特效始终朝着当前飞行方向")]
		[fsSerializeAs("align")]
		[MemoryPackOrder(7)]
		public bool alignToPath = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Game.Base.UniScript.CanvasCore.Design.Name("到达距离(米)", 0)]
		[Tooltip("离终点小于这个距离就算到达并回收这一条，0 为飞到终点才回收")]
		[fsSerializeAs("arrive")]
		[MemoryPackOrder(8)]
		public float arriveDistance;

		[Game.Base.UniScript.CanvasCore.Design.Name("持续时间(秒)", 0)]
		[Tooltip("最长显示时间，到时间强制结束；0 为全部到达后自然结束")]
		[fsSerializeAs("dur")]
		[MemoryPackOrder(9)]
		public float duration;

		[HideInInspector]
		[fsSerializeAs("fromPoint")]
		[MemoryPackOrder(10)]
		public int fromPointID;

		[HideInInspector]
		[fsSerializeAs("toPoint")]
		[MemoryPackOrder(11)]
		public int toPointID;

		[HideInInspector]
		[fsSerializeAs("fromOffset")]
		[MemoryPackOrder(12)]
		public Vector3 fromOffset;

		[HideInInspector]
		[fsSerializeAs("toOffset")]
		[MemoryPackOrder(13)]
		public Vector3 toOffset;

		[NonSerialized]
		public FlowOutput output;

		static TS_PlayFlyEffect()
		{
			TS_PlayFlyEffect.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_711_default;
			__obf_state_711_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_PlayFlyEffect>())
				{
					goto __obf_state_711_7;
				}
				goto IL_0087;
			__obf_state_711_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_711_2;
				}
				goto IL_00a0;
			__obf_state_711_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00a0;
			__obf_state_711_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_PlayFlyEffect[]>)(new ArrayFormatter<TS_PlayFlyEffect>()));
				goto IL_003e;
			__obf_state_711_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_PlayFlyEffect.EFlyDirection>())
				{
					goto __obf_state_711_6;
				}
				return;
			__obf_state_711_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_PlayFlyEffect[]>())
				{
					goto __obf_state_711_1;
				}
				goto IL_003e;
			__obf_state_711_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_PlayFlyEffect.EFlyDirection>)(new UnmanagedFormatter<EFlyDirection>()));
				return;
			__obf_state_711_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_PlayFlyEffect>)(new TS_PlayFlyEffectFormatter()));
					goto IL_0087;
				}
			IL_00a0:
				goto __obf_state_711_3;
			IL_003e:
				goto __obf_state_711_5;
			IL_0087:
				goto __obf_state_711_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_PlayFlyEffect? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (21) : ExprUtility.Add((-225272162), (225272183)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.direction);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.count, in value.speed, in value.arcOffset, in value.arcHeight, in value.arcRandom, in value.alignToPath, in value.arriveDistance, in value.duration, in value.fromPointID, in value.toPointID, in value.fromOffset, in value.toOffset, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_PlayFlyEffect? value)
		{
			int num = 121;
			EFlyDirection eFlyDirection = default;
			byte b = default;
			int num8 = default;
			Dictionary<string, object> inputPortValues = default;
			string grouptag = default;
			int iD = default;
			float num9 = default;
			float num11 = default;
			float num10 = default;
			float num12 = default;
			bool flag = default;
			float num3 = default;
			float num2 = default;
			int num6 = default;
			int num7 = default;
			Vector3 vector2 = default;
			Vector3 vector = default;
			int num5 = default;
			string uID = default;
			string text3 = default;
			string text = default;
			string text2 = default;
			byte b2 = default;
			int num13 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TS_PlayFlyEffect.EFlyDirection>(out *(TS_PlayFlyEffect.EFlyDirection*)((UIntPtr)(&eFlyDirection)));
					if (b != 7)
					{
						num = 30;
						break;
					}
					goto IL_0b06;
				case 120:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 128;
						break;
					}
					goto IL_0b06;
				case 139:
					value.count = num8;
					goto IL_12c5;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 137;
						break;
					}
					goto IL_0b06;
				case 78:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eFlyDirection = value.direction;
					text2 = value.res;
					num8 = value.count;
					num9 = value.speed;
					num11 = value.arcOffset;
					num10 = value.arcHeight;
					num12 = value.arcRandom;
					flag = value.alignToPath;
					num3 = value.arriveDistance;
					num2 = value.duration;
					num6 = value.fromPointID;
					num7 = value.toPointID;
					vector2 = value.fromOffset;
					vector = value.toOffset;
					num5 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TS_PlayFlyEffect.EFlyDirection>(out *(TS_PlayFlyEffect.EFlyDirection*)((UIntPtr)(&eFlyDirection)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num11)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num12)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					goto IL_0c6b;
				case 140:
					value.duration = num2;
					goto IL_09c4;
				case 74:
					value._inputPortValues = inputPortValues;
					goto IL_16d6;
				case 45:
					if (2 <= b)
					{
						num = 92;
						break;
					}
					goto IL_11bd;
				case 69:
					if (17 <= b)
					{
						num = 33;
						break;
					}
					goto IL_103b;
				case 43:
					value.arcRandom = num12;
					goto IL_0712;
				case 82:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0b06;
				case 63:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_08ed;
				case 132:
					if (2 <= b)
					{
						num = 102;
						break;
					}
					goto IL_10f5;
				case 83:
					if (5 <= b)
					{
						num = 112;
						break;
					}
					goto IL_1428;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num12)));
					if (b != 13)
					{
						num = 20;
						break;
					}
					goto IL_0b06;
				case 6:
					num = ((b > b2) ? 13 : 24);
					break;
				case 8:
					value._UID = uID;
					value._name = text3;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.direction = eFlyDirection;
					value.res = text2;
					value.count = num8;
					value.speed = num9;
					value.arcOffset = num11;
					value.arcHeight = num10;
					value.arcRandom = num12;
					value.alignToPath = flag;
					value.arriveDistance = num3;
					value.duration = num2;
					value.fromPointID = num6;
					value.toPointID = num7;
					value.fromOffset = vector2;
					value.toOffset = vector;
					value.nodeIndex = num5;
					return;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 93;
						break;
					}
					goto IL_0b06;
				case 98:
					value.toPointID = num7;
					goto IL_0cb3;
				case 80:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 86;
						break;
					}
					goto IL_0b06;
				case 103:
					if (10 <= b)
					{
						num = 25;
						break;
					}
					goto IL_1913;
				case 27:
					value._tag = text;
					goto IL_08ed;
				case 87:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 67;
						break;
					}
					goto IL_08c8;
				case 102:
					value._name = text3;
					goto IL_10f5;
				case 40:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eFlyDirection = value.direction;
					text2 = value.res;
					num8 = value.count;
					num9 = value.speed;
					num11 = value.arcOffset;
					num10 = value.arcHeight;
					num12 = value.arcRandom;
					flag = value.alignToPath;
					num3 = value.arriveDistance;
					num2 = value.duration;
					num6 = value.fromPointID;
					num7 = value.toPointID;
					vector2 = value.fromOffset;
					vector = value.toOffset;
					num5 = value.nodeIndex;
					goto IL_0a5e;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num12)));
					if (b != 13)
					{
						num = 70;
						break;
					}
					goto IL_0b06;
				case 42:
					value.toOffset = vector;
					goto IL_05f6;
				case 105:
					if (8 <= b)
					{
						num = 135;
						break;
					}
					goto IL_08bc;
				case 51:
					if (ExprUtility.Multiply((-875938825), (1760768908)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0b71;
				case 100:
					value.arcHeight = num10;
					goto IL_12b9;
				case 71:
					if (17 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0f3a;
				case 53:
					value.direction = eFlyDirection;
					goto IL_10c7;
				case 92:
					value._name = text3;
					goto IL_11bd;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 20)
					{
						num = 88;
						break;
					}
					goto IL_0b06;
				case 86:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 72;
						break;
					}
					goto IL_0b06;
				case 133:
					value.fromOffset = vector2;
					goto IL_04db;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 17)
					{
						num = 34;
						break;
					}
					goto IL_0b06;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b != (12))
					{
						num = 9;
						break;
					}
					goto IL_0b06;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 55;
						break;
					}
					goto IL_0b06;
				case 101:
					if (value == null)
					{
						goto IL_0bdd;
					}
					goto IL_0c6b;
				case 104:
					value._tag = text;
					goto IL_1338;
				case 48:
					value.fromPointID = num6;
					goto IL_0f3a;
				case 64:
					value.nodeIndex = num5;
					return;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					_ = 21;
					goto IL_0b06;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 2;
						break;
					}
					goto IL_0b06;
				case 130:
					value.arcOffset = num11;
					goto IL_1839;
				case 58:
					if (13 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0712;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 90;
						break;
					}
					goto IL_0b06;
				case 32:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 127;
						break;
					}
					goto IL_186d;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 18)
					{
						num = 118;
						break;
					}
					goto IL_0b06;
				case 59:
					if (11 <= b)
					{
						num = 130;
						break;
					}
					goto IL_1839;
				case 21:
					if (5 <= b)
					{
						num = 122;
						break;
					}
					goto IL_1047;
				case 122:
					value._ID = iD;
					goto IL_1047;
				case 126:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 49;
						break;
					}
					goto IL_0b06;
				case 84:
					value = null;
					return;
				case 3:
					value.duration = num2;
					goto IL_076a;
				case 28:
					if (18 <= b)
					{
						num = 111;
						break;
					}
					goto IL_17bc;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 29;
						break;
					}
					goto IL_0b06;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 17)
					{
						num = 94;
						break;
					}
					goto IL_0b06;
				case 31:
					value.count = num8;
					goto IL_18ea;
				case 85:
					value.direction = eFlyDirection;
					goto IL_1312;
				case 56:
					if (21 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 106:
					if (6 <= b)
					{
						num = 124;
						break;
					}
					goto IL_0c5f;
				case 124:
					value._inputPortValues = inputPortValues;
					goto IL_0c5f;
				case 46:
					value = new TS_PlayFlyEffect();
					num = (MemoryPackSerializer.release ? 125 : 52);
					break;
				case 39:
					num = ((value != null) ? 78 : 141);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num11)));
					if (b != 11)
					{
						num = 108;
						break;
					}
					goto IL_0b06;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					if (b != 10)
					{
						num = 22;
						break;
					}
					goto IL_0b06;
				case 123:
					value.arriveDistance = num3;
					goto IL_0a8d;
				case 115:
					num4 = 21;
					goto IL_192b;
				case 81:
					uID = null;
					text3 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					eFlyDirection = (EFlyDirection)ExprUtility.Multiply((-1691519837), (0));
					text2 = null;
					num8 = 0;
					num9 = 1913848805;
					num11 = 1913848805;
					num10 = 1913848805;
					num12 = 1913848805;
					flag = (byte)(0) != 0;
					num3 = 1913848805;
					num2 = 1913848805;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					num7 = 0;
					vector2 = default;
					vector = default;
					num5 = 0;
					goto IL_0a5e;
				case 35:
					value.arriveDistance = num3;
					goto IL_0ab1;
				case 141:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TS_PlayFlyEffect.EFlyDirection>(out *(TS_PlayFlyEffect.EFlyDirection*)((UIntPtr)(&eFlyDirection)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, float, float, float, float, bool, float, float, int, int, Vector3, Vector3, int>(out *(int*)((UIntPtr)(&num8)), out *(float*)((UIntPtr)(&num9)), out *(float*)((UIntPtr)(&num11)), out *(float*)((UIntPtr)(&num10)), out *(float*)((UIntPtr)(&num12)), out *(bool*)((UIntPtr)(&flag)), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num6)), out *(int*)((UIntPtr)(&num7)), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector)), out *(int*)((UIntPtr)(&num5)));
					goto IL_0bdd;
				case 110:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0f2e;
				case 117:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 80;
						break;
					}
					goto IL_0b06;
				case 116:
					value._grouptag = grouptag;
					goto IL_0c3d;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 138;
						break;
					}
					goto IL_0b06;
				case 129:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0ab1;
				case 11:
					if (19 <= b)
					{
						num = 133;
						break;
					}
					goto IL_04db;
				case 41:
					if (20 <= b)
					{
						num = 42;
						break;
					}
					goto IL_05f6;
				case 112:
					value._ID = iD;
					goto IL_1428;
				case 125:
					if ((1) <= b)
					{
						num = 89;
						break;
					}
					goto IL_1143;
				case 44:
					value.res = text2;
					goto IL_11b1;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 19)
					{
						num = 76;
						break;
					}
					goto IL_0b06;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 60;
						break;
					}
					goto IL_0b06;
				case 135:
					value.res = text2;
					goto IL_08bc;
				case 14:
					value.arcRandom = num12;
					goto IL_0a77;
				case 15:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_1312;
				case 36:
					value.nodeIndex = num5;
					return;
				case 127:
					value.alignToPath = flag;
					goto IL_186d;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TS_PlayFlyEffect.EFlyDirection>(out *(TS_PlayFlyEffect.EFlyDirection*)((UIntPtr)(&eFlyDirection)));
					if (b != 7)
					{
						num = 126;
						break;
					}
					goto IL_0b06;
				case 99:
					if (21 <= b)
					{
						num = 64;
						break;
					}
					return;
				case 134:
					if (16 <= b)
					{
						num = 3;
						break;
					}
					goto IL_076a;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 18)
					{
						num = 109;
						break;
					}
					goto IL_0b06;
				case 136:
					value.arcOffset = num11;
					goto IL_105f;
				case 75:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 123;
						break;
					}
					goto IL_0a8d;
				case 19:
					b2 = (byte)num13;
					num = ((b != b2) ? 6 : 39);
					break;
				case 128:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0b06;
				case 24:
					num = ((value != null) ? 40 : 81);
					break;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 65;
						break;
					}
					goto IL_0b06;
				case 10:
					if ((12) <= b)
					{
						num = 23;
						break;
					}
					goto IL_163e;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 97;
						break;
					}
					goto IL_0b06;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 104;
						break;
					}
					goto IL_1338;
				case 131:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 37;
						break;
					}
					goto IL_0b06;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num11)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 38;
						break;
					}
					goto IL_0b06;
				case 47:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 120;
						break;
					}
					goto IL_0b06;
				case 1:
					if (11 <= b)
					{
						num = 136;
						break;
					}
					goto IL_105f;
				case 95:
					if (18 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0cb3;
				case 113:
					if (13 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0a77;
				case 25:
					value.speed = num9;
					goto IL_1913;
				case 89:
					value._UID = uID;
					goto IL_1143;
				case 62:
					if (ExprUtility.Add((-603827156), (603827175)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_13dd;
				case 68:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_10c7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 115 : 5);
					}
					else
					{
						num = 84;
					}
					break;
				case 61:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 117;
						break;
					}
					goto IL_0b06;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 9)
					{
						num = 131;
						break;
					}
					goto IL_0b06;
				case 12:
					value.fromOffset = vector2;
					goto IL_13dd;
				case 23:
					value.arcHeight = num10;
					goto IL_163e;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 20)
					{
						num = 114;
						break;
					}
					goto IL_0b06;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_PlayFlyEffect)), ((b2)), ((b)));
					return;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 21)
					{
					}
					goto IL_0b06;
				case 33:
					value.fromPointID = num6;
					goto IL_103b;
				case 0:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_11b1;
				case 54:
					value._UID = uID;
					goto IL_124b;
				case 57:
					if (10 <= b)
					{
						num = 26;
						break;
					}
					goto IL_1291;
				case 91:
					if (9 <= b)
					{
						num = 139;
						break;
					}
					goto IL_12c5;
				case 52:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_124b;
				case 26:
					value.speed = num9;
					goto IL_1291;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 9)
					{
						num = 96;
						break;
					}
					goto IL_0b06;
				case 119:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_16d6;
				case 67:
					value.alignToPath = flag;
					goto IL_08c8;
				case 7:
					value._grouptag = grouptag;
					goto IL_0f2e;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 16)
					{
						num = 50;
						break;
					}
					goto IL_0b06;
				case 111:
					value.toPointID = num7;
					goto IL_17bc;
				case 18:
					if (9 <= b)
					{
						num = 31;
						break;
					}
					goto IL_18ea;
				case 17:
					value.toOffset = vector;
					goto IL_0b71;
				case 66:
					if (16 <= b)
					{
						num = 140;
						break;
					}
					goto IL_09c4;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 79;
						break;
					}
					goto IL_0b06;
				case 107:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 100;
						break;
					}
					goto IL_12b9;
				case 5:
					num4 = 21;
					goto IL_192b;
				case 77:
					if (3 <= b)
					{
						num = 116;
						break;
					}
					goto IL_0c3d;
				case 97:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
						if (b != 16)
						{
							num = 73;
							break;
						}
						goto IL_0b06;
					}
					IL_1839:
					num = 10;
					break;
					IL_10f5:
					num = 110;
					break;
					IL_1338:
					num = 21;
					break;
					IL_0bdd:
					num = 46;
					break;
					IL_1291:
					num = 59;
					break;
					IL_124b:
					num = 132;
					break;
					IL_08ed:
					num = 83;
					break;
					IL_04db:
					num = 41;
					break;
					IL_12c5:
					num = 103;
					break;
					IL_13dd:
					num = 51;
					break;
					IL_10c7:
					num = 105;
					break;
					IL_0f3a:
					num = 28;
					break;
					IL_12b9:
					num = 113;
					break;
					IL_163e:
					num = 58;
					break;
					IL_0712:
					num = 32;
					break;
					IL_0b71:
					num = 99;
					break;
					IL_08bc:
					num = 18;
					break;
					IL_05f6:
					num = 56;
					break;
					IL_105f:
					num = 107;
					break;
					IL_0a5e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 61 : 82);
						break;
					}
					goto IL_0b06;
					IL_103b:
					num = 95;
					break;
					IL_0a77:
					num = 87;
					break;
					IL_0b06:
					num = 101;
					break;
					IL_11b1:
					num = 91;
					break;
					IL_1143:
					num = 45;
					break;
					IL_11bd:
					num = 77;
					break;
					IL_08c8:
					num = 129;
					break;
					IL_0c3d:
					num = 63;
					break;
					IL_0f2e:
					num = 4;
					break;
					IL_0ab1:
					num = 66;
					break;
					IL_192b:
					num13 = num4;
					num = 19;
					break;
					IL_0a8d:
					num = 134;
					break;
					IL_1913:
					num = 1;
					break;
					IL_16d6:
					num = 15;
					break;
					IL_0cb3:
					num = 62;
					break;
					IL_0c5f:
					num = 68;
					break;
					IL_1312:
					num = 0;
					break;
					IL_18ea:
					num = 57;
					break;
					IL_09c4:
					num = 71;
					break;
					IL_17bc:
					num = 11;
					break;
					IL_076a:
					num = 69;
					break;
					IL_0c6b:
					num = 8;
					break;
					IL_1047:
					num = 106;
					break;
					IL_1428:
					num = 119;
					break;
					IL_186d:
					num = 75;
					break;
				}
			}
		}
	}
}
