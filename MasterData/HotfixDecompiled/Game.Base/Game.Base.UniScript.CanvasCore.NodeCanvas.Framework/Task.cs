namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[fsDeserializeOverwrite]
	[SpoofAOT]
	[GraphType(EGraphType.Graph)]
	public abstract class Task : ISerializationCollectable, IHasHandler
	{
		[AttributeUsage(AttributeTargets.Field)]
		protected class GetFromAgentAttribute : Attribute
		{
		}

		[fsSerializeAs("_isDisabled")]
		[MemoryPackOrder(-100)]
		[LubanIgnore]
		public bool _isUserDisabled;

		private object _parent;

		private ITaskSystem _ownerSystem;

		protected IUniAgent _currentAgent;

		private bool _isInitSuccess;

		protected AHandler _handlerCache;

		protected bool bFindHandler;

		public object parent
		{
			get
			{
				return _parent;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002c;
				IL_002c:
				num = 1;
				goto IL_0008;
				IL_0008:
				object obj = default;
				Task task = default;
				while (true)
				{
					Task task2;
					object obj2;
					switch (num)
					{
					case 1:
						task2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							task = task2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						task2 = task;
						obj2 = obj;
						TraceRt.WO((obj2), (287431977));
						goto IL_007a;
					case 3:
						{
							task._parent = obj;
							return;
						}
						IL_007a:
						obj = obj2;
						task = task2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((326616074));
				goto IL_002c;
			}
		}

		public ITaskSystem ownerSystem
		{
			get
			{
				return _ownerSystem;
			}
			protected set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003c;
				IL_003c:
				num = 3;
				goto IL_0008;
				IL_0008:
				Task task = default;
				ITaskSystem taskSystem = default;
				while (true)
				{
					Task task2;
					ITaskSystem taskSystem2;
					switch (num)
					{
					case 2:
						task2 = task;
						taskSystem2 = taskSystem;
						TraceRt.WO((taskSystem2), (523356242));
						goto IL_0074;
					case 3:
						task2 = this;
						taskSystem2 = value;
						if (TraceRt.On)
						{
							taskSystem = taskSystem2;
							task = task2;
							num = 2;
							continue;
						}
						goto IL_0074;
					case 1:
						{
							task._ownerSystem = taskSystem;
							return;
						}
						IL_0074:
						taskSystem = taskSystem2;
						task = task2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((465516328));
				goto IL_003c;
			}
		}

		public Graph rootGraph
		{
			get
			{
				int num = 0;
				Graph graph = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					case 1:
						return ((Graph)(graph)).rootGraph;
					}
					Graph obj = _ownerSystem as Graph;
					if (obj == null)
					{
						graph = obj;
						num = 2;
					}
					else
					{
						graph = obj;
						num = 1;
					}
				}
			}
		}

		public IUniAgent ownerSystemAgent
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Task)(this)).ownerSystem == null)
						{
							return null;
						}
						break;
					case 1:
						return ((ITaskSystem)(((Task)(this)).ownerSystem)).agent;
					}
					num = 1;
				}
			}
		}

		public IBlackboard ownerSystemBlackboard
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Task)(this)).ownerSystem == null)
						{
							return null;
						}
						break;
					case 0:
						return ((ITaskSystem)(((Task)(this)).ownerSystem)).blackboard;
					}
					num = 0;
				}
			}
		}

		public FP ownerSystemElapsedTime
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (FP)(0);
					case 1:
						return ((ITaskSystem)(((Task)(this)).ownerSystem)).elapsedTime;
					}
					num = ((((Task)(this)).ownerSystem == null) ? 2 : 1);
				}
			}
		}

		public bool isUserEnabled
		{
			get
			{
				return (_isUserDisabled ? 1 : 0) == 0;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Task task = default;
				while (true)
				{
					Task task2;
					int num3;
					switch (num)
					{
					case 0:
						task2 = this;
						num3 = (((value ? 1 : 0) == 0) ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							task = task2;
							num = 3;
							continue;
						}
						goto IL_0099;
					case 3:
						task2 = task;
						num3 = TraceRt.WI((num2), (1060761098 ^ 0x388E79CB));
						goto IL_0099;
					case 1:
						{
							task._isUserDisabled = (byte)num2 != 0;
							return;
						}
						IL_0099:
						num2 = num3;
						task = task2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Add((903941966), (-374369257))), (value ? 1 : 0));
				goto IL_0020;
			}
		}

		public string obsolete => string.Empty;

		public string name
		{
			get
			{
				int num = 2;
				NameAttribute nameAttribute = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((string)(((Type)(GetType())).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).SplitCamelCase();
					case 1:
						return nameAttribute.name;
					}
					nameAttribute = ((Type)(GetType())).RTGetAttribute<NameAttribute>((((byte)(0))) != 0);
					num = ((nameAttribute != null) ? 1 : 0);
				}
			}
		}

		public string description => string.Empty;

		public string summaryInfo
		{
			get
			{
				int num = 2;
				object obj = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ZString.Concat((string)(((Task)(this)).info));
					case 0:
						obj = ((!(this as ConditionTask).Invert) ? "If " : "If <b>!</b> ");
						num = 6;
						break;
					case 6:
						return ZString.Concat((string)(obj), (string)(((Task)(this)).info));
					default:
						if (!(this is ActionTask))
						{
							num = 5;
							break;
						}
						goto IL_00c0;
					case 5:
						if (this is SimpleTask)
						{
							goto IL_00c0;
						}
						num = 4;
						break;
					case 4:
						num = ((!(this is ConditionTask)) ? 3 : 0);
						break;
					case 3:
						{
							return ((Task)(this)).info;
						}
						IL_00c0:
						num = 1;
						break;
					}
				}
			}
		}

		protected virtual string info => ((Task)(this)).name;

		public virtual Type agentType => null;

		public string agentInfo => "<b>Self</b>";

		public IUniAgent agent
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _currentAgent;
					case 2:
						return ((Task)(this)).ownerSystemAgent;
					}
					num = ((_currentAgent != null) ? 0 : 2);
				}
			}
		}

		public IBlackboard blackboard => ((Task)(this)).ownerSystemBlackboard;

		public T GetHandler<T>() where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((84749506));
			}
			if (!bFindHandler)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (ExprUtility.Multiply((-1730676325), (117151651))));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler);
				T val = handler;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (118684505));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				return null;
			}
			return _handlerCache as T;
		}

		public void ClearCxt()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 1;
			goto IL_0008;
			IL_0008:
			Task task = default;
			object obj = default;
			while (true)
			{
				Task task2;
				object obj2;
				switch (num)
				{
				case 0:
					task2 = task;
					obj2 = obj;
					TraceRt.WO((obj2), (416725611));
					goto IL_0086;
				case 1:
					((Task)(this)).ownerSystem = (ITaskSystem)(null);
					task2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						task = task2;
						num = 0;
						continue;
					}
					goto IL_0086;
				case 3:
					{
						task._currentAgent = (IUniAgent)obj;
						return;
					}
					IL_0086:
					obj = obj2;
					task = task2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((47409185));
			goto IL_0034;
		}

		public bool TryGetHandler<T>(out T handler) where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((508537622));
			}
			if (!bFindHandler)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (404969014));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler2);
				T val = handler2;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (322675028));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				handler = null;
				return (byte)(0) != 0;
			}
			handler = _handlerCache as T;
			return handler != null;
		}

		public Task()
		{
		}

		public static Task Create(Type type, ITaskSystem newOwnerSystem)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0066;
			IL_0066:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Type type2 = type;
					Type[] array = new Type[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = ((Type)(type)).GetFirstGenericParameterConstraintType();
					type = type2.MakeGenericType(array);
					goto IL_0023;
				}
				case 3:
					if (type.IsGenericTypeDefinition)
					{
						num = 2;
						continue;
					}
					goto IL_0023;
				case 1:
					{
						Task task = (Task)Activator.CreateInstance(type);
						BBParameter.SetBBFields((task), (IBlackboard)(((ITaskSystem)(newOwnerSystem)).blackboard));
						((Task)(task)).Validate((ITaskSystem)(newOwnerSystem));
						((Task)(task)).OnCreate((ITaskSystem)(newOwnerSystem));
						return task;
					}
					IL_0023:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((35548801));
			goto IL_0066;
		}

		public void Validate(ITaskSystem ownerSystem)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Task)(this)).SetOwnerSystem((ITaskSystem)(ownerSystem));
				((Task)(this)).OnValidate((ITaskSystem)(ownerSystem));
				((Task)(this)).GetHardError();
				return;
			}
			TraceRt.E0((440848149));
			goto IL_0040;
		}

		public void SetParent(object p)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Task)(this)).parent = (p);
				return;
			}
			TraceRt.E0((424220465));
			goto IL_0040;
		}

		public void SetOwnerSystem(ITaskSystem newOwnerSystem)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				Log.Assert((((newOwnerSystem != null) ? ((byte)1) : ((byte)0))) != 0, (string)("Null ITaskSystem set"));
				((Task)(this)).ownerSystem = (ITaskSystem)(newOwnerSystem);
				return;
			}
			TraceRt.E0((201966901));
			goto IL_0040;
		}

		public T RootGraph<T>() where T : Graph
		{
			return ((Task)(this)).rootGraph as T;
		}

		public T Agent<T>() where T : class
		{
			if (TraceRt.On)
			{
				TraceRt.E0((38112997));
			}
			return ((Task)(this)).agent as T;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 5;
			goto IL_000b;
			IL_000b:
			List<object> list = default;
			Task task = default;
			object obj2 = default;
			SerializationContext.SerializationFrame serializationFrame2 = default;
			while (true)
			{
				List<object> list2;
				Task task2;
				object obj;
				switch (num)
				{
				case 1:
					list.Add(task);
					return;
				case 3:
					if (obj2 != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					list2 = SerializationContext.Current.allTasks;
					task2 = this;
					if (TraceRt.On)
					{
						task = task2;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_0117;
				case 6:
					obj = serializationFrame2.allTasks;
					goto IL_00fd;
				case 4:
					list2 = list;
					task2 = task;
					TraceRt.WS((409529207));
					goto IL_0117;
				case 5:
				{
					SerializationContext.SerializationFrame serializationFrame = SerializationContext.Current;
					if (serializationFrame == null)
					{
						serializationFrame2 = serializationFrame;
						num = 2;
					}
					else
					{
						serializationFrame2 = serializationFrame;
						num = 6;
					}
					continue;
				}
				case 2:
					{
						obj = null;
						goto IL_00fd;
					}
					IL_0117:
					task = task2;
					list = list2;
					num = 1;
					continue;
					IL_00fd:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1991313980), (-1507583417))));
			goto IL_0048;
		}

		protected bool Set(IUniAgent newAgent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0071;
			IL_0071:
			num = 5;
			goto IL_000b;
			IL_000b:
			bool result = default;
			int num2 = default;
			Task task = default;
			while (true)
			{
				Task task2;
				int num3;
				switch (num)
				{
				case 6:
					if (_currentAgent == newAgent)
					{
						num = 3;
						continue;
					}
					goto IL_00a6;
				case 2:
					task2 = this;
					num3 = ((result = ((Task)(this)).Initialize((IUniAgent)(newAgent))) ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						task = task2;
						num = 4;
						continue;
					}
					goto IL_00e0;
				case 3:
					return _isInitSuccess;
				case 5:
					if (_currentAgent != null && newAgent != null)
					{
						num = 6;
						continue;
					}
					goto IL_00a6;
				case 4:
					task2 = task;
					num3 = TraceRt.WI((num2), (29762697));
					goto IL_00e0;
				case 0:
					{
						task._isInitSuccess = (byte)num2 != 0;
						return result;
					}
					IL_00e0:
					num2 = num3;
					task = task2;
					num = 0;
					continue;
					IL_00a6:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((41636241));
			goto IL_0071;
		}

		private bool Initialize(IUniAgent newAgent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0058;
			IL_0058:
			num = 9;
			goto IL_000b;
			IL_000b:
			string text = default;
			Task task2 = default;
			IUniAgent uniAgent2 = default;
			while (true)
			{
				Task task;
				IUniAgent uniAgent;
				switch (num)
				{
				case 5:
					text = ((Task)(this)).OnInit();
					num = ((text == null) ? 4 : 1);
					continue;
				case 10:
					task2._currentAgent = uniAgent2;
					if (_currentAgent == null)
					{
						num = 0;
						continue;
					}
					goto IL_0134;
				case 0:
					if (((Task)(this)).agentType != null)
					{
						num = 3;
						continue;
					}
					goto IL_0134;
				case 3:
					return ((Task)(this)).Error((string)(ZString.Concat((string)("Failed to resolve Agent to requested type '"), (Type)(((Task)(this)).agentType), (string)("', or new Agent is NULL. Does the Agent has the requested Component?"))), (string)("Execution"));
				case 1:
					return ((Task)(this)).Error((string)(text), (string)("Execution"));
				case 9:
					task = this;
					uniAgent = newAgent;
					if (TraceRt.On)
					{
						uniAgent2 = uniAgent;
						task2 = task;
						num = 2;
						continue;
					}
					goto IL_019b;
				case 7:
					num = (((Task)(this)).InitializeFieldAttributes((IUniAgent)(_currentAgent)) ? 5 : 6);
					continue;
				case 2:
					task = task2;
					uniAgent = uniAgent2;
					TraceRt.WO((uniAgent), (ExprUtility.Multiply((-349971231), (1884191879))));
					goto IL_019b;
				case 6:
					return (byte)(0) != 0;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_0134:
					num = 7;
					continue;
					IL_019b:
					uniAgent2 = uniAgent;
					task2 = task;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((509192871));
			goto IL_0058;
		}

		private bool InitializeFieldAttributes(IUniAgent newAgent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0008;
			IL_0008:
			FieldInfo[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_ = array[num2];
					num2 += 1;
					goto IL_008a;
				case 4:
					num = ((num2 >= array.Length) ? 0 : 3);
					continue;
				case 2:
					array = ((Type)(GetType())).RTGetFields();
					num2 = 0;
					goto IL_008a;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_008a:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((202143820));
			goto IL_0038;
		}

		protected bool Error(string error, string tag = "Execution")
		{
			return (byte)(0) != 0;
		}

		protected void SendEvent(string name)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Task)(this)).ownerSystem != null)
					{
						goto IL_0076;
					}
					return;
				case 2:
					((ITaskSystem)(((Task)(this)).ownerSystem)).SendEvent((string)(name), (null), (this));
					return;
				}
				break;
				IL_0076:
				num = 2;
			}
			TraceRt.E0((361591437));
			goto IL_0057;
		}

		protected void SendEvent<T>(string name, T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((435170277));
			}
			if (((Task)(this)).ownerSystem != null)
			{
				((Task)(this)).ownerSystem.SendEvent(name, value, this);
			}
		}

		public virtual string GetWarningOrError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0266;
			IL_0266:
			num = 19;
			goto IL_000c;
			IL_000c:
			BBParameter bBParameter = default;
			FieldInfo fieldInfo = default;
			int num2 = default;
			FieldInfo[] array = default;
			object value = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (!((BBParameter)(bBParameter)).isDefined)
					{
						num = 23;
						continue;
					}
					goto IL_008f;
				case 8:
					if (((Type)(typeof(BBParameter))).RTIsAssignableFrom((Type)(fieldInfo.FieldType)))
					{
						num = 22;
						continue;
					}
					goto IL_008f;
				case 9:
					num2 += 1;
					goto IL_03e0;
				case 15:
					return ZString.Format((string)("* Required parameter '{0}' is null"), (string)(((string)(fieldInfo.Name)).SplitCamelCase()));
				case 18:
					fieldInfo = array[num2];
					if (((MemberInfo)(fieldInfo)).RTIsDefined<RequiredFieldAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 7;
						continue;
					}
					goto IL_008f;
				case 13:
					return ZString.Format((string)("* Required string field '{0}' is null or empty"), (string)(((string)(fieldInfo.Name)).SplitCamelCase()));
				case 10:
					if (fieldInfo.FieldType == typeof(string))
					{
						num = 24;
						continue;
					}
					goto IL_01b1;
				case 7:
					value = fieldInfo.GetValue(this);
					if (value != null)
					{
						num = 17;
						continue;
					}
					goto IL_01e8;
				case 3:
					return ZString.Format((string)("* BBParameter '{0}' is null"), (string)(((string)(fieldInfo.Name)).SplitCamelCase()));
				case 16:
					if (((Task)(this)).agentType != null)
					{
						num = 12;
						continue;
					}
					goto IL_0242;
				case 6:
					array = ((Type)(GetType())).RTGetFields();
					num2 = 0;
					goto IL_03e0;
				case 20:
					return ZString.Concat((string)("* "), (string)(text2));
				case 19:
					text2 = ((Task)(this)).GetHardError();
					num = ((text2 != null) ? 20 : 1);
					continue;
				case 22:
					bBParameter = value as BBParameter;
					num = ((bBParameter != null) ? 14 : 3);
					continue;
				case 11:
					return ZString.Format((string)("* '{0}' target agent is null"), (string)(((Task)(this)).agentType.Name));
				case 0:
					return ZString.Format((string)("* Required field '{0}' is null"), (string)(((string)(fieldInfo.Name)).SplitCamelCase()));
				case 17:
					if (!value.Equals(null))
					{
						num = 10;
						continue;
					}
					goto IL_01e8;
				case 23:
					if (((BBParameter)(bBParameter)).isNoneOrNull)
					{
						num = 15;
						continue;
					}
					goto IL_008f;
				case 5:
					num = ((!(((Task)(this)).obsolete != string.Empty)) ? 16 : 21);
					continue;
				case 4:
					if (num2 < array.Length)
					{
						num = 18;
						continue;
					}
					return null;
				case 12:
					if (((Task)(this)).agent == null)
					{
						num = 11;
						continue;
					}
					goto IL_0242;
				case 24:
					if (string.IsNullOrEmpty((string)value))
					{
						num = 13;
						continue;
					}
					goto IL_01b1;
				case 1:
				{
					string text = ((Task)(this)).OnErrorCheck();
					if (text != null)
					{
						return text;
					}
					num = 5;
					continue;
				}
				case 21:
					{
						return ZString.Format((string)("Task is obsolete: '{0}'"), (string)(((Task)(this)).obsolete));
					}
					IL_03e0:
					num = 4;
					continue;
					IL_0242:
					num = 6;
					continue;
					IL_01e8:
					num = 0;
					continue;
					IL_008f:
					num = 9;
					continue;
					IL_01b1:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((497774681));
			goto IL_0266;
		}

		protected virtual string OnErrorCheck()
		{
			return null;
		}

		private string GetHardError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_011e;
			IL_011e:
			num = 6;
			goto IL_0008;
			IL_0008:
			ISerializedReflectedInfo serializedReflectedInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (this is IReflectedWrapper)
					{
						num = 3;
						continue;
					}
					goto IL_0129;
				case 2:
					return ZString.Format((string)("Missing Reflected Info '{0}'"), (string)(((ISerializedReflectedInfo)(serializedReflectedInfo)).AsString()));
				case 3:
					serializedReflectedInfo = ((IReflectedWrapper)(this as IReflectedWrapper)).GetSerializedInfo();
					if (serializedReflectedInfo != null)
					{
						num = 1;
						continue;
					}
					goto IL_0129;
				case 1:
					if (((ISerializedReflectedInfo)(serializedReflectedInfo)).AsMemberInfo() == null)
					{
						num = 2;
						continue;
					}
					goto IL_0129;
				case 6:
					num = ((!(this is IMissingRecoverable)) ? 5 : 4);
					continue;
				case 4:
					{
						return ZString.Format((string)("Missing Task '{0}'"), (((IMissingRecoverable)(this as IMissingRecoverable)).missingType));
					}
					IL_0129:
					return null;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-105222616), (158109063))));
			goto IL_011e;
		}

		protected virtual string OnInit()
		{
			return null;
		}

		public virtual void OnCreate(ITaskSystem ownerSystem)
		{
		}

		public virtual void OnValidate(ITaskSystem ownerSystem)
		{
		}

		[Obsolete("Use OnDrawGizmosSelected")]
		public virtual void OnDrawGizmos()
		{
			((Task)(this)).OnDrawGizmosSelected();
		}

		public virtual void OnDrawGizmosSelected()
		{
		}

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Task)(this)).summaryInfo;
			}
			TraceRt.E0((385695218));
			goto IL_0032;
		}
	}
}
