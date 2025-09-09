using LibrarySystem.Models;
using System;

var library = new LibraryManager();

// 添加图书
library.AddItem(new Novel(1, "The Hobbit", "J.R.R. Tolkien"));
library.AddItem(new Magazine(2, "National Geographic", 202));
library.AddItem(new TextBook(3, "Physics 101", "Pearson"));

// 注册会员
var alice = new Member("Alice");
var bob = new Member("Bob");
library.RegisterMember(alice);
library.RegisterMember(bob);

// 展示目录
library.ShowCatalog();

// Alice 借 3 本
for (int id = 1; id <= 3; id++)
{
    var item = library.FindItemById(id);
    if (item != null) Console.WriteLine(alice.BorrowItem(item));
}

// 尝试借第 4 本
var newNovel = new Novel(4, "Dune", "Frank Herbert");
Console.WriteLine(alice.BorrowItem(newNovel));   // 应提示超限