-- AIWatchon_GoldenPrincessDark watch on when ready
-- function index start with 0

function Forward_Wander()
	self:ChangeWatchOnMoveAction(0, 100, 0, 0, 100, 0);
end

function Back_Wander()
	self:ChangeWatchOnMoveAction(0, 100, 0, 0, 0, 100);
end

function Stop_Wander()
	self:ChangeWatchOnMoveAction(0, 100, 0, 0, 0, 0);
end


function Near_Wander_0()
	self:ChangeWatchOnMoveAction(2, 6, 60, 30, 10, 10);
end

function Near_Wander_1()
	self:ChangeWatchOnMoveAction(2, 6, 20, 60, 10, 10);
end

function Near_Wander_2()
	self:ChangeWatchOnMoveAction(2, 6, 40, 40, 10, 10);
end


function Far_Wander_0()
	self:ChangeWatchOnMoveAction(6, 10, 40, 30, 10, 20);
end

function Far_Wander_1()
	self:ChangeWatchOnMoveAction(6, 10, 20, 50, 10, 20);
end

function Far_Wander_2()
	self:ChangeWatchOnMoveAction(6, 10, 25, 45, 10, 20);
end