namespace VGame.SGSR2
{
	public sealed class SGSR2DirectPassController
	{
		private readonly SGSR2RuntimeSettings options;

		private readonly SGSR2TwoPassFSPass twoPassPass;

		private readonly SGSR2ThreePassCSPass threePassPass;

		public bool IsValid
		{
			get
			{
				if (options == null)
				{
					return false;
				}
				switch (options.mode)
				{
				case SGSR2Mode.TwoPassFS:
					if (twoPassPass != null)
					{
						return twoPassPass.IsValid;
					}
					return false;
				case SGSR2Mode.ThreePassCS:
					if (threePassPass != null)
					{
						return threePassPass.IsValid;
					}
					return false;
				default:
					return false;
				}
			}
		}

		public SGSR2DirectPassController(SGSR2RuntimeResources resources, SGSR2RuntimeSettings settings)
		{
			options = settings;
			if (!(resources == null))
			{
				twoPassPass = new SGSR2TwoPassFSPass(resources.convertShader, resources.upscaleShader);
				threePassPass = new SGSR2ThreePassCSPass(resources.convertCS, resources.activateCS, resources.upscaleCS, resources.sharpenCS);
			}
		}

		public bool Execute(CommandBuffer cmd, SGSR2DirectPassContext context)
		{
			if (options == null || context.source == null || context.destination == null)
			{
				return false;
			}
			return options.mode switch
			{
				SGSR2Mode.TwoPassFS => twoPassPass.Execute(cmd, context, options), 
				SGSR2Mode.ThreePassCS => threePassPass.Execute(cmd, context, options), 
				_ => false, 
			};
		}

		public void ResetHistory(Camera camera)
		{
			if (!(camera == null))
			{
				if (twoPassPass != null)
				{
					twoPassPass.ResetHistory(camera);
				}
				if (threePassPass != null)
				{
					threePassPass.ResetHistory(camera);
				}
			}
		}

		public void Dispose()
		{
			if (twoPassPass != null)
			{
				twoPassPass.Dispose();
			}
			if (threePassPass != null)
			{
				threePassPass.Dispose();
			}
		}
	}
}
