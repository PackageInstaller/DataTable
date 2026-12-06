-- AIWatchon_Probe watch on when ready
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
	self:ChangeWatchOnMoveAction(1, 8, 30, 25, 40, 5);
end

function Near_Wander_1()
	self:ChangeWatchOnMoveAction(1, 8, 25, 30, 40, 5);
end

function Near_Wander_2()
	self:ChangeWatchOnMoveAction(1, 8, 25, 20, 5, 50);
end



function Far_Wander_0()
	self:ChangeWatchOnMoveAction(3, 10, 40, 35, 20, 5);
end

function Far_Wander_1()
	self:ChangeWatchOnMoveAction(3, 10, 35, 40, 20, 5);
end

function Far_Wander_2()
	self:ChangeWatchOnMoveAction(3, 10, 40, 45, 10, 5);
end