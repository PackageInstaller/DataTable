namespace VGame.Mono.Graphics
{
	public class CharMaterialControllerManager
	{
		public static CharMaterialControllerManager Instance;

		private List<CharMaterialController> CharMaterialControllers = new List<CharMaterialController>();

		public int Version { get; private set; }

		static CharMaterialControllerManager()
		{
			if (Instance == null)
			{
				Instance = new CharMaterialControllerManager();
			}
		}

		public void AddCharMaterialController(CharMaterialController item)
		{
						goto __obf_state_249_default;
			__obf_state_249_1:
				{
					CharMaterialControllers.Add(item);
					int num2 = ((CharMaterialControllerManager)(this)).Version;
					((CharMaterialControllerManager)(this)).Version = (num2 + (1));
					BlendShapeTinyWeightClamp.EnsureRunner();
					return;
				}
			__obf_state_249_default:
				if (!CharMaterialControllers.Contains(item))
				{
					goto __obf_state_249_1;
				}
				return;


		}

		public void RemoveCharMaterialController(CharMaterialController item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = ((CharMaterialControllerManager)(this)).Version;
					((CharMaterialControllerManager)(this)).Version = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				}
				}
				if (CharMaterialControllers.Remove(item))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public int GetCharMaterialController()
		{
			return CharMaterialControllers.Count;
		}

		public List<CharMaterialController> GetCharMaterialControllers()
		{
			return CharMaterialControllers;
		}
	}
}
