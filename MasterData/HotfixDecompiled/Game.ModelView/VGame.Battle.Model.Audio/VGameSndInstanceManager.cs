namespace VGame.Battle.Model.Audio
{
	public class VGameSndInstanceManager
	{
		private static VGameSndInstanceManager _instance;

		private Queue<VGameSndInstance> _poolList = new Queue<VGameSndInstance>();

		private Dictionary<ulong, ulong> _segmentCursor = new Dictionary<ulong, ulong>();

		private Dictionary<ulong, int> _inUse = new Dictionary<ulong, int>();

		private ulong uniqueNum = (ulong)(1);

		public const ulong IllegalInstanceID = 0uL;

		public static VGameSndInstanceManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new VGameSndInstanceManager();
				}
				return _instance;
			}
		}

		public int Count => _poolList.Count;

		public VGameSndInstance BorrowSndInstance(ulong instanceid)
		{
			int num = 5;
			ulong num2 = default;
			VGameSndInstance vGameSndInstance = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!_inUse.ContainsKey(num2)) ? 1 : 4);
					break;
				case 2:
					if (VGameAudioModuleID.IsSegmentStart((instanceid)))
					{
						num = 8;
						break;
					}
					num2 = instanceid;
					goto IL_0114;
				case 8:
					num2 = ((VGameSndInstanceManager)(this)).AllocateInSegment((instanceid));
					goto IL_0114;
				case 1:
					_inUse[num2] = 1;
					goto IL_0037;
				case 7:
					vGameSndInstance = _poolList.Dequeue();
					goto IL_015c;
				case 4:
				{
					Dictionary<ulong, int> inUse = _inUse;
					ulong key = num2;
					int num3 = inUse[key];
					inUse[key] = num3 + (1);
					goto IL_0037;
				}
				default:
					vGameSndInstance = null;
					if (_poolList.Count > 3)
					{
						num = 7;
						break;
					}
					goto IL_015c;
				case 0:
					num2 = ((VGameSndInstanceManager)(this)).AllocateAutoId();
					goto IL_0114;
				case 3:
					{
						((VGameSndInstance)(vGameSndInstance)).setInstanceId((num2));
						return vGameSndInstance;
					}
					IL_0037:
					num = 3;
					break;
					IL_015c:
					if (vGameSndInstance == null)
					{
						vGameSndInstance = new VGameSndInstance();
					}
					num = ((instanceid != 0L) ? 2 : 0);
					break;
					IL_0114:
					num = 6;
					break;
				}
			}
		}

		private ulong AllocateInSegment(ulong segmentStart)
		{
			int num = 6;
			ulong num7 = default;
			ulong num5 = default;
			ulong num6 = default;
			ulong num3 = default;
			ulong num4 = default;
			ulong value = default;
			ulong num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((num7 < num5) ? 2 : 5);
					break;
				case 7:
					_segmentCursor[segmentStart] = num6;
					return num3;
				case 3:
					if (num3 > num4)
					{
						goto IL_005e;
					}
					goto IL_01d2;
				case 5:
					Log.LogWarning((string)(ZString.Concat((string)("[VGameSndInstanceManager] 段 "), (string)(segmentStart.ToString()), (string)(" 内 ID 全部被占用，强制复用 "), (string)(value.ToString()))));
					num2 = value + (ulong)(1);
					if (num2 > num4)
					{
						num2 = segmentStart;
					}
					num = 9;
					break;
				default:
					num4 = VGameAudioModuleID.GetSegmentEnd((segmentStart));
					num5 = (ulong)10000;
					if (!_segmentCursor.TryGetValue(segmentStart, out value))
					{
						value = segmentStart;
					}
					num = 0;
					break;
				case 0:
					num3 = value;
					num7 = (ulong)(0);
					goto IL_01ea;
				case 1:
					num7 += (ulong)(1);
					goto IL_01ea;
				case 8:
					num3 += (ulong)(1);
					if (num3 > num4)
					{
						num3 = segmentStart;
					}
					num = 1;
					break;
				case 4:
					num = (((VGameSndInstanceManager)(this)).IsInstanceIdOccupied((num3)) ? 8 : 11);
					break;
				case 11:
					num6 = num3 + (ulong)(1);
					if (num6 > num4)
					{
						num6 = segmentStart;
					}
					num = 7;
					break;
				case 2:
					if (num3 >= segmentStart)
					{
						num = 3;
						break;
					}
					goto IL_005e;
				case 9:
					{
						_segmentCursor[segmentStart] = num2;
						return value;
					}
					IL_005e:
					num3 = segmentStart;
					goto IL_01d2;
					IL_01d2:
					num = 4;
					break;
					IL_01ea:
					num = 10;
					break;
				}
			}
		}

		private bool IsInstanceIdOccupied(ulong id)
		{
			int num = 2;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return value > ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (byte)(0) != 0;
				}
				num = (_inUse.TryGetValue(id, out value) ? 0 : 1);
			}
		}

		private ulong AllocateAutoId()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 >= 10000) ? 3 : 5);
					break;
				case 6:
					num = (((VGameSndInstanceManager)(this)).IsInstanceIdOccupied((uniqueNum)) ? 0 : 1);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007a;
				case 4:
					uniqueNum = (ulong)(1);
					goto IL_0136;
				case 1:
					return uniqueNum;
				case 5:
					uniqueNum = (ulong)ExprUtility.Add(((long)uniqueNum), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (uniqueNum == 0L)
					{
						num = 4;
						break;
					}
					goto IL_0136;
				case 2:
					uniqueNum = (ulong)(1);
					goto IL_00b6;
				case 9:
					if (uniqueNum >= (ulong)100000)
					{
						num = 2;
						break;
					}
					goto IL_00b6;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007a;
				case 3:
					{
						return uniqueNum;
					}
					IL_00b6:
					num = 6;
					break;
					IL_0136:
					num = 9;
					break;
					IL_007a:
					num = 7;
					break;
				}
			}
		}

		public void ReturnSndInstance(VGameSndInstance ins)
		{
			int num = 1;
			int value = default;
			Queue<VGameSndInstance>.Enumerator enumerator = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((!_inUse.TryGetValue(((VGameSndInstance)(ins)).instanceID, out value)) ? 9 : 7);
					break;
				case 6:
					if (enumerator.Current == ins)
					{
						num = 8;
						break;
					}
					goto IL_0103;
				case 8:
					flag = (byte)(1) != 0;
					goto IL_0119;
				case 2:
					_inUse[((VGameSndInstance)(ins)).instanceID] = value - (1);
					return;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					enumerator = _poolList.GetEnumerator();
					goto IL_0103;
				case 4:
					enumerator.Dispose();
					if (!flag)
					{
						num = 0;
						break;
					}
					goto IL_00d0;
				case 0:
					_poolList.Enqueue(ins);
					goto IL_00d0;
				case 5:
					if (!enumerator.MoveNext())
					{
						goto IL_0119;
					}
					num = 6;
					break;
				case 7:
					num = ((value > (1)) ? 2 : 3);
					break;
				case 3:
					_inUse.Remove(((VGameSndInstance)(ins)).instanceID);
					VGameSoundEngine.UnregisterGameObj((((VGameSndInstance)(ins)).instanceID));
					return;
				case 9:
					{
						VGameSoundEngine.UnregisterGameObj((((VGameSndInstance)(ins)).instanceID));
						return;
					}
					IL_0119:
					num = 4;
					break;
					IL_0103:
					num = 5;
					break;
					IL_00d0:
					num = 10;
					break;
				}
			}
		}
	}
}
