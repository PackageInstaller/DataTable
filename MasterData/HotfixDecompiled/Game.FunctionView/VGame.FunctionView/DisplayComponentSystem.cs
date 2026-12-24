namespace VGame.FunctionView
{
	[FriendOf(typeof(DisplayComponent))]
	public static class DisplayComponentSystem
	{
		public static DisplayContext AddContext(this DisplayComponent self, int storyID, DisplayContext context, bool activeImmediately = false)
		{
						goto __obf_state_189_default;
			__obf_state_189_default:
				if (((DisplayComponent)(self)).Contexts == null)
				{
					goto __obf_state_189_2;
				}
				goto IL_0039;
			__obf_state_189_1:
				((DisplayComponent)(self)).ActiveStoryID = (storyID);
				goto IL_0041;
			__obf_state_189_2:
				((DisplayComponent)(self)).Contexts = (Dictionary<int, DisplayContext>)(new Dictionary<int, DisplayContext>());
				goto IL_0039;
			__obf_state_189_3:
				((DisplayComponent)(self)).Contexts[storyID] = context;
				if (activeImmediately)
				{
					goto __obf_state_189_1;
				}
				goto IL_0041;
			__obf_state_189_4:
				{
					((DisplayComponent)(self)).PreloadStoryID = (storyID);
					return context;
				}
			IL_0039:
				goto __obf_state_189_3;
			IL_0041:
				goto __obf_state_189_4;


		}

		public static bool RemoveContext(this DisplayComponent self, int storyID)
		{
			return ((DisplayComponent)(self)).Contexts.Remove(storyID);
		}

		public static DisplayContext GetContext(this DisplayComponent self, int storyID)
		{
			return ((DisplayComponent)(self)).Contexts.GetValueOrDefault(storyID);
		}

		public static DisplayContext GetActiveContext(this DisplayComponent self)
		{
			return ((DisplayComponent)(self)).Contexts.GetValueOrDefault(((DisplayComponent)(self)).ActiveStoryID);
		}

		public static DisplayContext GetPreloadContext(this DisplayComponent self)
		{
			return ((DisplayComponent)(self)).Contexts.GetValueOrDefault(((DisplayComponent)(self)).PreloadStoryID);
		}

		public static void SetActiveStoryID(this DisplayComponent self, int storyID)
		{
			((DisplayComponent)(self)).ActiveStoryID = (storyID);
		}
	}
}
