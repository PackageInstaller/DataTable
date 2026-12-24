namespace ET
{
	[EnableMethod]
	[DebuggerDisplay("ViewName,nq")]
	[ChildOf(null)]
	public sealed class Scene : Entity, IDestroy
	{
		public int Zone { get; }

		public SceneType SceneType { get; }

		public string Name { get; set; }

		public new Entity Domain
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(247))
				{
					return WrappersManagerImpl.GetPatch(247).__Gen_Wrap_94(this);
				}
				return domain;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(248))
				{
					WrappersManagerImpl.GetPatch(248).__Gen_Wrap_23(this, value);
				}
				else
				{
					domain = value;
				}
			}
		}

		public new Entity Parent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(213))
				{
					return WrappersManagerImpl.GetPatch(213).__Gen_Wrap_94(this);
				}
				return parent;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(249))
				{
					WrappersManagerImpl.GetPatch(249).__Gen_Wrap_23(this, value);
				}
				else if (value != null)
				{
					parent = value;
					parent.Children.Add(Id, this);
				}
			}
		}

		protected override string ViewName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(250))
				{
					return WrappersManagerImpl.GetPatch(250).__Gen_Wrap_7(this);
				}
				return $"{GetType().Name} ({SceneType})";
			}
		}

		public Scene(long instanceId, int zone, SceneType sceneType, string name, Entity parent)
		{
			Id = instanceId;
			InstanceId = instanceId;
			Zone = zone;
			SceneType = sceneType;
			Name = name;
			IsCreated = true;
			Parent = parent;
			Domain = this;
			IsRegister = true;
			Log.Info($"scene create: {SceneType} {Name} {Id} {InstanceId} {Zone}");
		}

		public Scene(long id, long instanceId, int zone, SceneType sceneType, string name, Entity parent)
		{
			Id = id;
			InstanceId = instanceId;
			Zone = zone;
			SceneType = sceneType;
			Name = name;
			IsCreated = true;
			Parent = parent;
			Domain = this;
			IsRegister = true;
			Log.Info($"scene create: {SceneType} {Name} {Id} {InstanceId} {Zone}");
		}

		public Scene Get(long id)
		{
			if (WrappersManagerImpl.IsPatched(246))
			{
				return WrappersManagerImpl.GetPatch(246).__Gen_Wrap_107(this, id);
			}
			if (Children == null)
			{
				return null;
			}
			if (!Children.TryGetValue(id, out var value))
			{
				return null;
			}
			return value as Scene;
		}

		public string <>iFixBaseProxy_get_ViewName()
		{
			return base.ViewName;
		}
	}
}
