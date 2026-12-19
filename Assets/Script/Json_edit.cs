using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using System.IO;
using static Json_edit;
//using Newtonsoft.Json;

public class Json_edit : MonoBehaviour
{

    [Serializable]
    public class Card
    {
        public string url_image;
        public int category_id;
        public string name;
    }

   
    [Serializable]
    public class Cards
    {
        public List<Card> items = new List<Card>();
    }
    public Cards cards;
    public string _NAME;
    public int _ID;
    public string _URL;

 
   
    public List<GameObject> catsobj = new List<GameObject>();


    Admin_script admin = new Admin_script();
    public GameObject prefabCard;

    public Cards card;

    public Transform parent;
    public Transform Cat1;
    public Transform Cat2;
    public Transform Cat3;
    public Transform Cat4;
    public Transform Cat5;
    public GameObject cat;
    public GameObject cat2;
    public GameObject cat3;

    public string json;

 void Start()
    {
        catsobj.Add(cat);
         catsobj.Add(cat2);
          catsobj.Add(cat3);
        admin = GameObject.Find("~Admin").GetComponent<Admin_script>();

    }

 


    

    public Card creat_card_food1()
    {
        Card card_class = new Card
        {
            
            name = "Яблоко",
            url_image = "Apple.jpg",
            category_id = 0,
        };
        return card_class;
    }

     public Card creat_card_food2()
    {
        Card card_class = new Card
        {

            name = "Хлеб",
            url_image = "Bread.jpg",
            category_id = 0,
        };
        return card_class;
    }

    public Card creat_card_food3()
    {
        Card card_class = new Card
        {

            name = "Бургер",
            url_image = "Burger.jpg",
            category_id = 0,
        };
        return card_class;
    }

    public Card creat_card_food4()
    {
        Card card_class = new Card
        {

            name = "Торт",
            url_image = "Cake.jpg",
            category_id = 0,
        };
        return card_class;
    }

    public Card creat_card_food5()
    {
        Card card_class = new Card
        {

            name = "Чипсы",
            url_image = "Chips.jpg",
            category_id = 0,
        };
        return card_class;
    }

        public Card creat_card_food6()
    {
        Card card_class = new Card
        {

            name = "Груша",
            url_image = "Pear.jpg",
            category_id = 0,
        };
        return card_class;
    }

        public Card creat_card_food7()
    {
        Card card_class = new Card
        {

            name = "Сасика",
            url_image = "Sausage.jpg",
            category_id = 0,
        };
        return card_class;
    }

        public Card creat_card_food8()
    {
        Card card_class = new Card
        {

            name = "Котлеты",
            url_image = "Chops.jpg",
            category_id = 0,
        };
        return card_class;
    }

        public Card creat_card_food9()
    {
        Card card_class = new Card
        {

            name = "Конфеты",
            url_image = "Сandy.jpg",
            category_id = 0,
        };
        return card_class;
    }

        public Card creat_card_food10()
    {
        Card card_class = new Card
        {

            name = "Сыр",
            url_image = "Сheese.jpg",
            category_id = 0,
        };
        return card_class;
    }

    public Card creat_card_food11()
    {
        Card card_class = new Card
        {

            name = "Шоколад",
            url_image = "Chocolate.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food12()
    {
        Card card_class = new Card
        {

            name = "Завтрак",
            url_image = "Brearfast.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food13()
    {
        Card card_class = new Card
        {

            name = "Обед",
            url_image = "Dinner.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food14()
    {
        Card card_class = new Card
        {

            name = "Каша",
            url_image = "Porridge.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food15()
    {
        Card card_class = new Card
        {

            name = "Салат",
            url_image = "Salad.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food16()
    {
        Card card_class = new Card
        {

            name = "Суп",
            url_image = "Soup.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food17()
    {
        Card card_class = new Card
        {

            name = "Ужин",
            url_image = "Supper.jpg",
            category_id = 0,
        };
        return card_class;
    }
    public Card creat_card_food18()
    {
        Card card_class = new Card
        {

            name = "Вода",
            url_image = "Water.jpg",
            category_id = 0,
        };
        return card_class;
    }

    public Card creat_card_Odezhda1()
    {
        Card card_class = new Card
        {

            name = "Кепка",
            url_image = "Cap.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda2()
    {
        Card card_class = new Card
        {

            name = "Перчатка",
            url_image = "Gloves.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda3()
    {
        Card card_class = new Card
        {

            name = "Шапка",
            url_image = "Hat.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda4()
    {
        Card card_class = new Card
        {

            name = "Трусы",
            url_image = "Underpants.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda5()
    {
        Card card_class = new Card
        {

            name = "Джинсы",
            url_image = "Jeans.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda6()
    {
        Card card_class = new Card
        {

            name = "Обутки",
            url_image = "Shoes.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda7()
    {
        Card card_class = new Card
        {

            name = "Шорты",
            url_image = "Short.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda8()
    {
        Card card_class = new Card
        {

            name = "Тапки",
            url_image = "Slippers.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda9()
    {
        Card card_class = new Card
        {

            name = "Футболка",
            url_image = "T_short.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda10()
    {
        Card card_class = new Card
        {

            name = "Желетка",
            url_image = "Vest.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda11()
    {
        Card card_class = new Card
        {

            name = "Штаны",
            url_image = "Trousers.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_Odezhda12()
    {
        Card card_class = new Card
        {

            name = "Носки",
            url_image = "Socks.jpg",
            category_id = 1,
        };
        return card_class;
    }
    public Card creat_card_Odezhda13()
    {
        Card card_class = new Card
        {

            name = "Майка",
            url_image = "Singlet.jpg",
            category_id = 1,
        };
        return card_class;
    }

    public Card creat_card_a_wish1()
    {
        Card card_class = new Card
        {

            name = "Мечтать",
            url_image = "Dream.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish2()
    {
        Card card_class = new Card
        {

            name = "Пить",
            url_image = "to_drink.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish3()
    {
        Card card_class = new Card
        {

            name = "Кушать",
            url_image = "to_eat.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish4()
    {
        Card card_class = new Card
        {

            name = "Злиться",
            url_image = "Get_angry.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish5()
    {
        Card card_class = new Card
        {

            name = "Слушать",
            url_image = "Hear.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish6()
    {
        Card card_class = new Card
        {

            name = "Писать",
            url_image = "write.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish7()
    {
        Card card_class = new Card
        {

            name = "Прыгать",
            url_image = "Jump.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish8()
    {
        Card card_class = new Card
        {

            name = "Играть",
            url_image = "Play.jpg",
            category_id = 2,
        };
        return card_class;

    }
    public Card creat_card_a_wish9()
    {
        Card card_class = new Card
        {

            name = "Говорить",
            url_image = "Speak.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish10()
    {
        Card card_class = new Card
        {

            name = "Мыться",
            url_image = "bathe.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish11()
    {
        Card card_class = new Card
        {

            name = "Звонить",
            url_image = "callphone.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish12()
    {
        Card card_class = new Card
        {

            name = "Помогать",
            url_image = "help.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish13()
    {
        Card card_class = new Card
        {

            name = "Выйти",
            url_image = "leave.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish14()
    {
        Card card_class = new Card
        {

            name = "Желать",
            url_image = "need.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish15()
    {
        Card card_class = new Card
        {

            name = "Резать",
            url_image = "to_cut.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish16()
    {
        Card card_class = new Card
        {

            name = "Гладить",
            url_image = "toiron.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish17()
    {
        Card card_class = new Card
        {

            name = "Чистить",
            url_image = "tobrush.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish18()
    {
        Card card_class = new Card
        {

            name = "Трогать",
            url_image = "touch.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish19()
    {
        Card card_class = new Card
        {

            name = "Мыть",
            url_image = "wash.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish20()
    {
        Card card_class = new Card
        {

            name = "Смотреть",
            url_image = "watch.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_a_wish21()
    {
        Card card_class = new Card
        {

            name = "Учиться",
            url_image = "to_study.jpg",
            category_id = 2,
        };
        return card_class;
    }

    public Card creat_card_tableware1()
    {
        Card card_class = new Card
        {

            name = "Вилка",
            url_image = "fork.jpg",
            category_id = 3,
        };
        return card_class;
    }
    
    public Card creat_card_tableware2()
    {
        Card card_class = new Card
        {

            name = "Нож",
            url_image = "knife.jpg",
            category_id = 3,
        };
        return card_class;
    }
   
    public Card creat_card_tableware3()
    {
        Card card_class = new Card
        {

            name = "Кружка",
            url_image = "mug.jpg",
            category_id = 3,
        };
        return card_class;
    }

    public Card creat_card_tableware4()
    {
        Card card_class = new Card
        {

            name = "Тарелка",
            url_image = "plate.jpg",
            category_id = 3,
        };
        return card_class;
    }

    public Card creat_card_tableware5()
    {
        Card card_class = new Card
        {

            name = "Ложка",
            url_image = "spoon.jpg",
            category_id = 3,
        };
        return card_class;
    }

    public Card creat_card_appliances1()
    {
        Card card_class = new Card
        {

            name = "Компьютер",
            url_image = "computer.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances2()
    {
        Card card_class = new Card
        {

            name = "Холодильник",
            url_image = "fridge.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances3()
    {
        Card card_class = new Card
        {

            name = "Утюг",
            url_image = "iron.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances4()
    {
        Card card_class = new Card
        {

            name = "Чайник",
            url_image = "kettle.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances5()
    {
        Card card_class = new Card
        {

            name = "Монитор",
            url_image = "monitor.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances6()
    {
        Card card_class = new Card
        {

            name = "Телефон",
            url_image = "phone.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances7()
    {
        Card card_class = new Card
        {

            name = "Экран",
            url_image = "screen.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances8()
    {
        Card card_class = new Card
        {

            name = "Плита",
            url_image = "stove.jpg",
            category_id = 4,
        };
        return card_class;
    }
    public Card creat_card_appliances9()
    {
        Card card_class = new Card
        {

            name = "Телевизор",
            url_image = "tv.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_appliances10()
    {
        Card card_class = new Card
        {

            name = "Стиральная машина",
            url_image = "washmachine.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card creat_card_linen1()
    {
        Card card_class = new Card
        {

            name = "Кровать",
            url_image = "bed.jpg",
            category_id = 5,
        };
        return card_class;
    }
    public Card creat_card_linen2()
    {
        Card card_class = new Card
        {

            name = "Одеяло",
            url_image = "blanket.jpg",
            category_id = 5,
        };
        return card_class;
    }
    public Card creat_card_linen3()
    {
        Card card_class = new Card
        {

            name = "Подушка",
            url_image = "pillow.jpg",
            category_id = 5,
        };
        return card_class;
    }
    public Card creat_card_linen4()
    {
        Card card_class = new Card
        {

            name = "Наволочка",
            url_image = "pillowcase.jpg",
            category_id = 5,
        };
        return card_class;
    }
    public Card creat_card_gigiena1()
    {
        Card card_class = new Card
        {

            name = "Зубная щётка",
            url_image = "teethbrush.jpg",
            category_id = 6,
        };
        return card_class;
    }
    public Card creat_card_gigiena2()
    {
        Card card_class = new Card
        {

            name = "Зубная паста",
            url_image = "toothpaste.jpg",
            category_id = 6,
        };
        return card_class;
    }
    public Card creat_card_dialoge1()
    {
        Card card_class = new Card
        {

            name = "Привет",
            url_image = "hi.jpg",
            category_id = 7,
        };
        return card_class;
    }
    public Card creat_card_dialoge2()
    {
        Card card_class = new Card
        {

            name = "Пожалуйста",
            url_image = "please.jpg",
            category_id = 7,
        };
        return card_class;
    }
    public Card creat_card_dialoge3()
    {
        Card card_class = new Card
        {

            name = "Вы",
            url_image = "youmany.jpg",
            category_id = 7,
        };
        return card_class;
    }
    public Card creat_card_dialoge4()
    {
        Card card_class = new Card
        {

            name = "Ты",
            url_image = "you.jpg",
            category_id = 7,
        };
        return card_class;
    }
    public Card creat_card_dialoge5()
    {
        Card card_class = new Card
        {

            name = "Работа",
            url_image = "work.jpg",
            category_id = 7,
        };
        return card_class;
    }
    public Card creat_card_color1()
    {
        Card card_class = new Card
        {

            name = "Бирюзовый",
            url_image = "biru.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color2()
    {
        Card card_class = new Card
        {

            name = "Чёрный",
            url_image = "black.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color3()
    {
        Card card_class = new Card
        {

            name = "Коричневый",
            url_image = "brown.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color4()
    {
        Card card_class = new Card
        {

            name = "Золотой",
            url_image = "golden.jpg",
            category_id = 8,
        };
        return card_class;
    }

    public Card creat_card_color5()
    {
        Card card_class = new Card
        {

            name = "Зелёный",
            url_image = "green.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color6()
    {
        Card card_class = new Card
        {

            name = "Голубой",
            url_image = "lblue.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color7()
    {
        Card card_class = new Card
        {

            name = "Нефритовый",
            url_image = "nefrite.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color8()
    {
        Card card_class = new Card
        {

            name = "Оранжевый",
            url_image = "orangecol.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color9()
    {
        Card card_class = new Card
        {

            name = "Фиолетовый",
            url_image = "purple.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color10()
    {
        Card card_class = new Card
        {

            name = "Красный",
            url_image = "red.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color11()
    {
        Card card_class = new Card
        {

            name = "Белый",
            url_image = "white.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color12()
    {
        Card card_class = new Card
        {

            name = "Жёлтый",
            url_image = "yellow.jpg",
            category_id = 8,
        };
        return card_class;
    }
    public Card creat_card_color13()
    {
        Card card_class = new Card
        {

            name = "Радужный",
            url_image = "rainbowgrad.jpg",
            category_id = 8,
        };
        return card_class;
    }

    public Card Category1()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "Eat.jpg",
            category_id = 0,
        };
        return card_class;
    }

    public Card Category2()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "Сloth.jpg",
            category_id = 1,
        };
        return card_class;
    }
    public Card Category3()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "Action.jpg",
            category_id = 2,
        };
        return card_class;
    }
    public Card Category4()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "Tableware.jpg",
            category_id = 3,
        };
        return card_class;
    }

    public Card Category5()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "appliances.jpg",
            category_id = 4,
        };
        return card_class;
    }

    public Card Category6()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "linen.jpg",
            category_id = 5,
        };
        return card_class;

    }
    public Card Category7()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "gigiena.jpg",
            category_id = 6,
        };
        return card_class;
    }
    public Card Category8()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "dialoge.jpg",
            category_id = 7,
        };
        return card_class;
    }
    public Card Category9()
    {
        Card card_class = new Card
        {

            name = "Category",
            url_image = "color.jpg",
            category_id = 8,
        };
        return card_class;
    }

    public void create_list_cards()
    {
        cards = new Cards();
        
        cards.items.Add(creat_card_food1());
        cards.items.Add(creat_card_food2());
        cards.items.Add(creat_card_food3());
        cards.items.Add(creat_card_food4());
        cards.items.Add(creat_card_food5());
        cards.items.Add(creat_card_food6());
        cards.items.Add(creat_card_food7());
        cards.items.Add(creat_card_food8());
        cards.items.Add(creat_card_food9());
        cards.items.Add(creat_card_food10());
        cards.items.Add(creat_card_food11());
        cards.items.Add(creat_card_food12());
        cards.items.Add(creat_card_food13());
        cards.items.Add(creat_card_food14());
        cards.items.Add(creat_card_food15());
        cards.items.Add(creat_card_food16());
        cards.items.Add(creat_card_food17());
        cards.items.Add(creat_card_food18());

        cards.items.Add(creat_card_Odezhda1());
        cards.items.Add(creat_card_Odezhda2());
        cards.items.Add(creat_card_Odezhda3());
        cards.items.Add(creat_card_Odezhda4());
        cards.items.Add(creat_card_Odezhda5());
        //cards.items.Add(creat_card_Odezhda6());
        cards.items.Add(creat_card_Odezhda7());
        cards.items.Add(creat_card_Odezhda8());
        cards.items.Add(creat_card_Odezhda9());
        cards.items.Add(creat_card_Odezhda10());
        cards.items.Add(creat_card_Odezhda11());
        cards.items.Add(creat_card_Odezhda12());
        cards.items.Add(creat_card_Odezhda13());


        cards.items.Add(creat_card_a_wish1());
        cards.items.Add(creat_card_a_wish2());
        cards.items.Add(creat_card_a_wish3());
        cards.items.Add(creat_card_a_wish4());
        cards.items.Add(creat_card_a_wish5());
        cards.items.Add(creat_card_a_wish6());
        cards.items.Add(creat_card_a_wish7());
        cards.items.Add(creat_card_a_wish8());
        cards.items.Add(creat_card_a_wish9());
        cards.items.Add(creat_card_a_wish10());
        cards.items.Add(creat_card_a_wish11());
        cards.items.Add(creat_card_a_wish12());
        cards.items.Add(creat_card_a_wish13());
        cards.items.Add(creat_card_a_wish14());
        //cards.items.Add(creat_card_a_wish15());
        cards.items.Add(creat_card_a_wish16());
        cards.items.Add(creat_card_a_wish17());
        cards.items.Add(creat_card_a_wish18());
        cards.items.Add(creat_card_a_wish19());
        cards.items.Add(creat_card_a_wish20());
        cards.items.Add(creat_card_a_wish21());
       
        cards.items.Add(creat_card_tableware1());
        cards.items.Add(creat_card_tableware2());
        cards.items.Add(creat_card_tableware3());
        cards.items.Add(creat_card_tableware4());
        cards.items.Add(creat_card_tableware5());

        cards.items.Add(creat_card_appliances1());
        cards.items.Add(creat_card_appliances2());
        cards.items.Add(creat_card_appliances3());
        cards.items.Add(creat_card_appliances4());
        cards.items.Add(creat_card_appliances5());
        cards.items.Add(creat_card_appliances6());
        cards.items.Add(creat_card_appliances7());
        cards.items.Add(creat_card_appliances8());
        cards.items.Add(creat_card_appliances9());
        cards.items.Add(creat_card_appliances10());

        cards.items.Add(creat_card_linen1());
        cards.items.Add(creat_card_linen2());
        cards.items.Add(creat_card_linen3());
        cards.items.Add(creat_card_linen4());

        cards.items.Add(creat_card_gigiena1());
        cards.items.Add(creat_card_gigiena2());
        
        cards.items.Add(creat_card_dialoge1());
        cards.items.Add(creat_card_dialoge2());
        cards.items.Add(creat_card_dialoge3());
        cards.items.Add(creat_card_dialoge4());
        cards.items.Add(creat_card_dialoge5());

        cards.items.Add(creat_card_color1());
        cards.items.Add(creat_card_color2());
        cards.items.Add(creat_card_color3());
        cards.items.Add(creat_card_color4());
        cards.items.Add(creat_card_color5());
        cards.items.Add(creat_card_color6());
        cards.items.Add(creat_card_color7());
        cards.items.Add(creat_card_color8());
        cards.items.Add(creat_card_color9());
        cards.items.Add(creat_card_color10());
        cards.items.Add(creat_card_color11());
        cards.items.Add(creat_card_color12());
        cards.items.Add(creat_card_color13());

        cards.items.Add(Category1());
        cards.items.Add(Category3());
        cards.items.Add(Category2());
        cards.items.Add(Category4());
        cards.items.Add(Category5());
        cards.items.Add(Category6());
        cards.items.Add(Category7());
        cards.items.Add(Category8());
        cards.items.Add(Category9());

        /* Debug.Log(cards.items.Count);
         Debug.Log(JsonUtility.ToJson(cards));*/
        json = JsonUtility.ToJson(cards, true);
        Debug.Log(json);
        System.IO.File.WriteAllText(Application.dataPath + "/cards3.json", json);
        

    }

    public void read_cards()
    {
        card = JsonUtility.FromJson<Cards>(File.ReadAllText(Application.dataPath + "/cards3.json"));
    }
    public void IniDesctop()
    {

        //Cards loadedCards = JsonUtility.FromJson<Cards>(card);
        foreach (Card cardd in card.items)
        {
            if(cardd.name == "Category")
            {
                admin.GiveImageCategory(cardd.category_id.ToString(), cardd.url_image);

            }
            else
            {
             GameObject card_obj = Instantiate(prefabCard);
            admin.CardToCategory(card_obj, cardd.category_id);
            admin.OffCategory();
            Card_object card_value = card_obj.GetComponent<Card_object>();
            card_value.category_id = cardd.category_id.ToString();
            card_value.name = cardd.name;
            card_value.url_image = cardd.url_image;
            card_value.Show();  
            }
           
        }

    }



   
}
