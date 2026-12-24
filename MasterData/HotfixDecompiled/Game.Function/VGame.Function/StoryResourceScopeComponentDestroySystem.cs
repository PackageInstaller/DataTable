namespace VGame.Function
{
	[FriendOf(typeof(StoryResourceScopeComponent))]
	public sealed class StoryResourceScopeComponentDestroySystem : DestroySystem<StoryResourceScopeComponent>
	{
		protected override void Destroy(StoryResourceScopeComponent self)
		{
			((StoryResourceScopeComponent)(self)).Release();
		}
	}
}
