namespace VGame.RenderCore
{
	public class VGameSceneComponentBase : MonoBehaviour, IVGameSceneComponent
	{
		public virtual EVGameSceneComponentType ComponentType { get; }

		private void Awake()
		{
			((VGameSceneComponentBase)(this)).Init();
		}

		private void Update()
		{
			((VGameSceneComponentBase)(this)).OnUpdate();
		}

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameSceneComponentBase)(this)).Apply();
					return;
				}
				((VGameSceneComponentBase)(this)).EnableAction();
				if (!VGameScene.RegistComponent((IVGameSceneComponent)(this)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			VGameScene.UnRegistComponent((IVGameSceneComponent)(this));
			((VGameSceneComponentBase)(this)).DisableAction();
		}

		protected virtual void Init()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void EnableAction()
		{
		}

		protected virtual void DisableAction()
		{
		}

		public virtual void Apply()
		{
		}
	}
}
