using Entitas;

namespace CustomGamePlay;

public static class CommonMatcher
{
	public static IMatcher LocalPawnMatcher { get; } = Matcher.AllOfTags(1);

	public static IMatcher RoleMatcher { get; } = Matcher.AllOfTags(1001);

	public static IMatcher LocalRoleMatcher { get; } = Matcher.AllOfTags(1002);

	public static IMatcher LocalOBPawneMatcher { get; } = Matcher.AllOfTags(2);

	public static IMatcher OBPawnMatcher { get; } = Matcher.AllOfTags(4);

	public static IMatcher PawnMatcher { get; } = Matcher.AnyOfTags(3);

	public static IMatcher AllPawnNotOBMatcher { get; } = Matcher.AllOfTags(3).NoneOfTags(4);

	public static IMatcher AllRealPawnMatcher { get; } = Matcher.AllOfTags(3).NoneOfTags(4, 35);

	public static IMatcher AnyPawnNotOBMatcher { get; } = Matcher.AnyOfTags(3).NoneOfTags(4);

	public static IMatcher AnyRealPawnMatcher { get; } = Matcher.AnyOfTags(3).NoneOfTags(4, 35);

	public static IMatcher AllBotMatcher { get; } = Matcher.AllOfTags(35, 1001, 46);

	public static IMatcher AllAliveRolePawnMatcher { get; } = Matcher.AllOfTags(1001, 46).NoneOfTags(17);
}
